using DataLibrary;
using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Util;
using System;
using System.ComponentModel;
using System.Threading.Tasks.Dataflow;
using static System.Net.Mime.MediaTypeNames;

namespace FaceRec
{
    internal class Program
    {
        // Global variables
        private static readonly string TrainingFacesPath = Path.Combine("Data", "Faces", "TrainingFaces");
        private static readonly string AuthorizedUserPath = Path.Combine("Data", "Faces", "AuthorizedUser");
        private static readonly string TrainedModelPath = Path.Combine("Data", "Faces", "TrainModel", "trained_faces.yml");
        private static readonly string HaarCascadePath = Path.Combine("Data", "haarcascade_frontalface_default.xml");
        private static readonly System.Drawing.Size imageSize = new System.Drawing.Size(400, 400);

        private static List<string> files = new List<string>();
        private static List<string> times = new List<string>();

        // Save location of detected faces
        private static readonly string DetectedFacesPath = Path.Combine("Data", "Faces", "DetectedFaces");

        // Timings
        private static TimeSpan RecognitionPeriod; // Run recognition in periods
        private static TimeSpan TotalRecognitionTime; // Total time to attempt recognition
        private static TimeSpan FaceDetectionInterval; // Interval between face detection attempts

        static async Task Main(string[] args) {
            // Load Settings
            SettingFileHandler settingFileHandler = new SettingFileHandler();
            Settings settings = settingFileHandler.Load();
            RecognitionPeriod = TimeSpan.FromSeconds(settings.RecognitionPeriod);
            TotalRecognitionTime = TimeSpan.FromMinutes(settings.TotalRecognitionTime);
            FaceDetectionInterval = TimeSpan.FromSeconds(settings.FaceDetectionInterval);

            Console.WriteLine("Facial Recognition Application");
            Console.WriteLine("-------------------------------");
            Console.WriteLine($"TotalRecognitionTime: {TotalRecognitionTime} min");
            Console.WriteLine($"FaceDetectionInterval: {FaceDetectionInterval} s");
            Console.WriteLine($"RecognitionPeriod: {RecognitionPeriod} s");
            Console.WriteLine("-------------------------------");

            // Check if trained model exists, if not, train a new one
            if (!File.Exists(TrainedModelPath)) {
                Console.WriteLine("Trained model not found. Starting training process...");
                TrainModel();
            }

            

            // Attempt facial recognition
            bool isAuthorizedUser = FaceRecognition();

            if (!isAuthorizedUser) {
                Console.WriteLine($"Authorized user not recognized within {TotalRecognitionTime} minutes.");
                ReportFileHandler reportFileHandler = new ReportFileHandler();
                reportFileHandler.Save(files, times);

                var alertService = new NotifyAth();
                var app = new RunNotify(alertService);
                await app.Run(DateTime.Now);
                ExecuteFunction();
            }
        }

        /// <summary>
        /// Trains the face recognition model using images from TrainingFaces directory
        /// </summary>
        private static void TrainModel() {
            try {
                Console.WriteLine("Starting model training...");

                // Ensure directories exist
                Directory.CreateDirectory(TrainingFacesPath);
                Directory.CreateDirectory(Path.GetDirectoryName(TrainedModelPath));

                // Get all training images
                var trainingImages = Directory.GetFiles(TrainingFacesPath, "*.jpg");
                if (trainingImages.Length == 0) {
                    throw new Exception("No training images found in TrainingFaces directory.");
                }

                // Load images and detect faces
                var faceImages = new VectorOfMat();
                var labels = new List<int>();
                int label = 0;

                var faceDetector = new CascadeClassifier(HaarCascadePath);

                foreach (var imagePath in trainingImages) {
                    // Load image
                    using var image = new Mat(imagePath);
                    using var grayImage = new Mat();
                    CvInvoke.CvtColor(image, grayImage, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);

                    // Detect faces
                    var faces = faceDetector.DetectMultiScale(grayImage, 1.1, 10);

                    if (faces.Length == 0) {
                        Console.WriteLine($"No faces detected in {Path.GetFileName(imagePath)}. Skipping...");
                        continue;
                    }

                    // For training, we assume one face per image
                    var face = faces[0];
                    using var faceMat = new Mat(grayImage, face);
                    using var resizedFace = new Mat();
                    CvInvoke.Resize(faceMat, resizedFace, imageSize);

                    faceImages.Push(resizedFace);
                    labels.Add(label);

                    Console.WriteLine($"Processed training image: {Path.GetFileName(imagePath)}");
                }

                if (faceImages.Size == 0) {
                    throw new Exception("No valid faces found in training images.");
                }

                // Convert labels to VectorOfInt
                var labelsVector = new VectorOfInt(labels.ToArray());

                // Train the model
                var faceRecognizer = new EigenFaceRecognizer();
                faceRecognizer.Train(faceImages, labelsVector);

                // Save the trained model
                faceRecognizer.Write(TrainedModelPath);
                Console.WriteLine($"Model trained successfully and saved to {TrainedModelPath}");
            }
            catch (Exception ex) {
                Console.WriteLine($"Error during training: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Performs facial recognition using the webcam
        /// </summary>
        /// <returns>True if authorized user is recognized within 5 minutes, false otherwise</returns>
        private static bool FaceRecognition() {
            Console.WriteLine("Starting facial recognition...");

            // Load the trained model
            var faceRecognizer = new EigenFaceRecognizer();
            faceRecognizer.Read(TrainedModelPath);

            // Load authorized user faces for comparison
            var authorizedFaces = LoadAuthorizedFaces();

            // Initialize face detector
            var faceDetector = new CascadeClassifier(HaarCascadePath);

            bool foundAuth = false;

            while (true) {
                // Initialize camera
                using (var capture = new VideoCapture(0)) {

                    foundAuth = false;

                    if (!capture.IsOpened) {
                        Console.WriteLine("Error: Camera not available.");
                        continue;
                    }

                    var startTime = DateTime.Now;
                    var lastDetectionTime = DateTime.MinValue;

                    while (DateTime.Now - startTime < TotalRecognitionTime) {
                        if (DateTime.Now - lastDetectionTime < FaceDetectionInterval) {
                            System.Threading.Thread.Sleep(2); // Short sleep to prevent CPU overload
                            continue;
                        }
                        lastDetectionTime = DateTime.Now;

                        // Capture frame
                        using var frame = new Mat();
                        capture.Read(frame);
                        if (frame.IsEmpty) continue;

                        // Convert to grayscale for face detection
                        using var grayFrame = new Mat();
                        CvInvoke.CvtColor(frame, grayFrame, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);

                        // Detect faces
                        var faces = faceDetector.DetectMultiScale(grayFrame, 1.1, 10);

                        if (faces.Length == 0) {
                            Console.WriteLine("No faces detected in current frame.");
                            Console.WriteLine($"Time remaining: {(TotalRecognitionTime - (DateTime.Now - startTime)).TotalSeconds:F0} seconds");
                            Console.Beep();
                            continue;
                        }

                        // Process each detected face
                        foreach (var face in faces) {
                            using var faceMat = new Mat(grayFrame, face);
                            using var resizedFace = new Mat();
                            CvInvoke.Resize(faceMat, resizedFace, imageSize);

                            // Save the detected face
                            SaveDetectedFace(frame);

                            // Recognize the face
                            var prediction = faceRecognizer.Predict(resizedFace);

                            // Check if the recognized face matches any authorized user
                            if (IsAuthorizedUser(resizedFace, authorizedFaces, prediction.Label)) {
                                Console.WriteLine("Authorized user recognized!");
                                foundAuth = true;
                                break;
                            } else {
                                Console.WriteLine("Unauthorized face detected.");
                                Console.Beep();
                            }
                        }
                        if (foundAuth) { break; }
                        Console.WriteLine($"Time remaining: {(TotalRecognitionTime - (DateTime.Now - startTime)).TotalSeconds:F0} seconds");
                    }

                }
                if (foundAuth) {
                    Console.WriteLine("Sleeping...\n");
                    System.Threading.Thread.Sleep(RecognitionPeriod);
                } else { break; }
            }
            return false;
        }

        /// <summary>
        /// Loads authorized user faces from the AuthorizedUser directory
        /// </summary>
        /// <returns>List of authorized face images</returns>
        private static List<Mat> LoadAuthorizedFaces() {
            var authorizedFaces = new List<Mat>();
            var faceDetector = new CascadeClassifier(HaarCascadePath);

            if (!Directory.Exists(AuthorizedUserPath)) {
                Directory.CreateDirectory(AuthorizedUserPath);
                Console.WriteLine("Warning: AuthorizedUser directory is empty.");
                return authorizedFaces;
            }

            var authorizedImages = Directory.GetFiles(AuthorizedUserPath, "*.jpg");
            if (authorizedImages.Length == 0) {
                Console.WriteLine("Warning: No authorized user images found.");
                return authorizedFaces;
            }

            foreach (var imagePath in authorizedImages) {
                using var image = new Mat(imagePath);
                using var grayImage = new Mat();
                CvInvoke.CvtColor(image, grayImage, Emgu.CV.CvEnum.ColorConversion.Bgr2Gray);

                var faces = faceDetector.DetectMultiScale(grayImage, 1.1, 10);
                if (faces.Length > 0) {
                    var face = faces[0];
                    using var faceMat = new Mat(grayImage, face);
                    using var resizedFace = new Mat();
                    CvInvoke.Resize(faceMat, resizedFace, imageSize);
                    authorizedFaces.Add(resizedFace.Clone());
                }
            }

            Console.WriteLine($"Loaded {authorizedFaces.Count} authorized face images.");
            Console.WriteLine("-------------------------------");
            return authorizedFaces;
        }

        /// <summary>
        /// Checks if a detected face matches any authorized user
        /// </summary>
        private static bool IsAuthorizedUser(Mat detectedFace, List<Mat> authorizedFaces, int predictedLabel) {
            if (authorizedFaces.Count == 0) return false;

            // Simple comparison - in a real application you'd use more sophisticated matching
            foreach (var authorizedFace in authorizedFaces) {
                using var diff = new Mat();
                CvInvoke.AbsDiff(detectedFace, authorizedFace, diff);
                var meanDiff = CvInvoke.Mean(diff);
                if (meanDiff.V0 < 30) // Threshold for similarity
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Executes when authorized user is not recognized within 5 minutes
        /// </summary>
        private static void ExecuteFunction() {
            Console.WriteLine("Executing security function...");
            Console.WriteLine("System locked due to unauthorized access attempt.");
        }

        /// <summary>
        /// Saves a detected face to the DetectedFaces folder with a timestamp
        /// </summary>
        /// <param name="faceImage">The face image to save</param>
        private static void SaveDetectedFace(Mat faceImage) {
            try {
                // Ensure the directory exists
                Directory.CreateDirectory(DetectedFacesPath);

                // Generate a unique filename with timestamp
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filename = Path.Combine(DetectedFacesPath, $"face_{timestamp}.jpg");

                files.Add($"face_{timestamp}.jpg");
                times.Add(timestamp);

                // Save the face image
                CvInvoke.Imwrite(filename, faceImage);
                Console.WriteLine($"Saved detected face to: {filename}");
            }
            catch (Exception ex) {
                Console.WriteLine($"Error saving face image: {ex.Message}");
            }
        }
    }
}
