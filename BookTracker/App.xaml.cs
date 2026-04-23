using BookTracker.Model;
using BookTracker.ViewModel;
using System.Configuration;
using System.Data;
using System.Windows;

namespace BookTracker
{
    public partial class App : Application
    {
        private LibraryModel _model;
        private LibraryViewModel _viewModel;
        private MainWindow _window;

        public App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _model = new LibraryModel();
            _viewModel = new LibraryViewModel(_model);
            _window = new MainWindow();
            _window.DataContext = _viewModel;
            _window.Show();
        }
    }
}
