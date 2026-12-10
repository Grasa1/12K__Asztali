using System.Configuration;
using System.Data;
using System.Windows;
using Vezérlőpult.ViewModels;

namespace Vezérlőpult
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ElevatorViewModel viewmodel = new ElevatorViewModel();
            MainWindow window = new MainWindow();
            window.DataContext = viewmodel;
            window.Show();

           
        }
        
    }

}
