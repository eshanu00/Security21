using AppUI.Models;
using AppUI.Views;
using DataLibrary;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace AppUI.Pages
{
    public partial class ReportsPage : Page
    {
        ReportFileHandler reportFileHandler = new ReportFileHandler();

        public ReportsPage() {
            InitializeComponent();
        }
        private void LoadReports(object sender, RoutedEventArgs e) {
            var reports = reportFileHandler.Load();

            var displayItems = reports.Select((r, i) => new ReportDisplayItem {
                FileNumber = i + 1,
                FileName = r.FileName,
                NumberOfCaptures = r.Files.Count,
                OriginalReport = r
            }).ToList();

            ReportsDataGrid.ItemsSource = displayItems;
        }

        private void ViewDetails_Click(object sender, RoutedEventArgs e) {
            var button = sender as Button;
            var reportItem = button.DataContext as ReportDisplayItem;

            var win = new ViewReport(reportItem.OriginalReport);
            win.Show();
        }
    }
}