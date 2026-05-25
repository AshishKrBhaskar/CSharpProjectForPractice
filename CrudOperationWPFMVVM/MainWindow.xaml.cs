using System.Windows;
using CrudOperationWPFMVVM.ViewModels;
using CrudOperationWPFMVVM.Services;

namespace CrudOperationWPFMVVM
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            var dataService = new DataService();
            var themeService = new ThemeService();
            this.DataContext = new MainWindowViewModel(dataService, themeService);
        }
    }
}