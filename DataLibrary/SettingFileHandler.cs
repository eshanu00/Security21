using System.Text.Json;

namespace DataLibrary
{
    public class SettingFileHandler
    {
        private readonly string _directoryPath = "Data/Settings";

        public SettingFileHandler() {
            Directory.CreateDirectory(_directoryPath);
        }
        public bool Save(double recognitionPeriod, double totalRecognitionTime, double faceDetectionInterval) {

            Settings settings = new Settings {
                RecognitionPeriod = recognitionPeriod,
                TotalRecognitionTime = totalRecognitionTime,
                FaceDetectionInterval = faceDetectionInterval
            };

            string fileName = $"{_directoryPath}/setting.json";
            string jsonString = JsonSerializer.Serialize(settings);

            try {
                File.WriteAllText(fileName, jsonString);
                return true;
            } catch (Exception e) { return false; }
        }

        public Settings Load() {
            Settings output = new();

            if (!File.Exists(_directoryPath)) {
                var files = Directory.GetFiles(_directoryPath, "setting.json", SearchOption.TopDirectoryOnly);

                if (files.Length == 0) {
                    return new Settings {
                        RecognitionPeriod = 1.0,
                        TotalRecognitionTime = 0.2,
                        FaceDetectionInterval = 1.0
                    };
                } else {
                    foreach (var file in files) {
                        var jsonString = File.ReadAllText(file);
                        output = JsonSerializer.Deserialize<Settings>(jsonString);
                    }
                }
            }
            return output;
        }
    }
}
