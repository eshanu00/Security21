using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AppUI.Pages;

namespace AppUI
{
    public partial class MainWindow : Window
    {
        public MainWindow() {
            InitializeComponent();
            DataContext = this;

            // Load home page by default
            NavigateToPage("Home");
        }

        public ICommand NavigateCommand => new RelayCommand(param => NavigateToPage(param as string));

        private void NavigateToPage(string page) {
            switch (page) {
                case "Home":
                    MainFrame.Content = new HomePage();
                    break;
                case "Reports":
                    MainFrame.Content = new ReportsPage();
                    break;
                case "Settings":
                    MainFrame.Content = new SettingsPage();
                    break;
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;

        public RelayCommand(Action<object> execute) {
            _execute = execute;
        }

        public event EventHandler CanExecuteChanged {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter) {
            _execute(parameter);
        }
    }
}