using DataLibrary;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace AppUI.Pages
{
    public partial class SettingsPage : Page, INotifyPropertyChanged
    {
        private double _recognitionPeriod = 0.0;
        private double _totalRecognitionTime = 0.0;
        private double _faceDetectionInterval = 0.0;

        public event PropertyChangedEventHandler PropertyChanged;

        // Properties
        public double RecognitionPeriod {
            get { return _recognitionPeriod; }
            set {
                _recognitionPeriod = value;
                OnPropertyChanged();
            }
        }
        public double TotalRecognitionTime {
            get { return _totalRecognitionTime; }
            set {
                _totalRecognitionTime = value;
                OnPropertyChanged();
            }
        }
        public double FaceDetectionInterval {
            get { return _faceDetectionInterval; }
            set {
                _faceDetectionInterval = value;
                OnPropertyChanged();
            }
        }

        public SettingsPage() {
            InitializeComponent();
            LoadPerSettings();
            DataContext = this;
        }

        private void SaveSettings(object sender, RoutedEventArgs e) {
            SettingFileHandler settingFileHandler = new SettingFileHandler();
            bool saved = settingFileHandler.Save(_recognitionPeriod, _totalRecognitionTime, _faceDetectionInterval);
            if (saved) { MessageBox.Show("Save Succussfully", "Save Setting"); }
            else { MessageBox.Show("Save Faild!", "Save Setting"); }
        }

        private void LoadPerSettings() {
            Settings settings = new SettingFileHandler().Load();

            _recognitionPeriod = settings.RecognitionPeriod;
            _totalRecognitionTime = settings.TotalRecognitionTime;
            _faceDetectionInterval = settings.FaceDetectionInterval;
        }

        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}