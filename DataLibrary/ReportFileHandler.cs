using System;
using System.IO;
using System.Text.Json;

namespace DataLibrary
{
    public class ReportFileHandler
    {
        private readonly string _directoryPath = "Data/JSONs";

        public ReportFileHandler() {
            Directory.CreateDirectory(_directoryPath);
        }

        public void Save(List<string> files, List<string> times) {
            string fileName = DateTime.Now.ToString();
            fileName = fileName.Replace("/", "-");
            fileName = fileName.Replace(":", "-");
            fileName = fileName.Replace(" ", "_");

            Report report = new Report {
                FileName = fileName,
                Files = files,
                Times = times
            };

            if (files.Count == 0) {
                report = new Report {
                    FileName = fileName,
                    Files = ["N/A"],
                    Times = ["N/A"]
                };
            }

            fileName = $"{_directoryPath}/{fileName}.json";
            string jsonString = JsonSerializer.Serialize(report);

            File.WriteAllText(fileName, jsonString);
        }

        public List<Report> Load() {
            List<Report> reports = new();

            if (!File.Exists(_directoryPath)) {
                var files = Directory.GetFiles(_directoryPath, "*.json", SearchOption.TopDirectoryOnly);

                if (files.Length == 0) {
                    return reports;
                } else {
                    foreach (var file in files) {
                        var jsonString = File.ReadAllText(file);
                        reports.Add(JsonSerializer.Deserialize<Report>(jsonString));
                    }
                }
            }
            return reports;
        }
    }
}