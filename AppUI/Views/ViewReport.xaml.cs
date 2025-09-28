using DataLibrary;
using AppUI.Models;
using System.IO;
using System.Windows;

namespace AppUI.Views
{
    /// <summary>
    /// Interaction logic for ViewReport.xaml
    /// </summary>
    public partial class ViewReport : Window
    {
        public ViewReport(Report report) {
            InitializeComponent();
            LoadReportData(report);
        }

        private void LoadReportData(Report report) {
            // Set table info
            IncidentTimeText.Text = report.FileName;
            CapturesCountText.Text = report.Files.Count.ToString();

            // Create collection of capture items
            var captures = new List<CaptureItem>();
            for (int i = 0; i < report.Files.Count; i++) {
                captures.Add(new CaptureItem {
                    FileName = report.Files[i],
                    Time = report.Times[i],
                    ImagePath = Path.GetFullPath(Path.Combine("Data", "Faces", "DetectedFaces", report.Files[i]))
                });
            }
            CapturesItemsControl.ItemsSource = captures;
        }

        private void Export_Button_Click(object sender, RoutedEventArgs e) {

        }
    }
}