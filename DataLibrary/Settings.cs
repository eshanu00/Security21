using System.Text.Json.Serialization;

namespace DataLibrary
{
    [Serializable]
    public class Settings
    {
        // Run recognition in periods
        [JsonPropertyName("recognitionPeriod")]
        public double RecognitionPeriod { get; set; }

        // Total time to attempt recognition
        [JsonPropertyName("totalRecognitionTime")]
        public double TotalRecognitionTime { get; set; }

        // Interval between face detection attempts
        [JsonPropertyName("faceDetectionInterval")]
        public double FaceDetectionInterval { get; set; }
    }
}
