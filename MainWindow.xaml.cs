using System.Windows;
using System.Windows.Controls;
using AnimalShelter.ViewModels;
using AnimalShelter.Views;

namespace AnimalShelter
{
    public partial class MainWindow : Window
    {
        private NavigationViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();
            _vm = new NavigationViewModel();
            DataContext = _vm;
            _vm.PropertyChanged += ViewModel_PropertyChanged;
            LoadView("AnimalsView");
        }

        private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "CurrentView")
            {
                LoadView(_vm.CurrentView);
            }
        }

        private void LoadView(string viewName)
        {
            UserControl? view = viewName switch
            {
                "AnimalsView" => new AnimalsView(),
                "AdoptersView" => new AdoptersView(),
                "AdoptionsView" => new AdoptionsView(),
                "ReportsView" => new ReportsView(),
                _ => new AnimalsView()
            };

            ContentGrid.Children.Clear();
            if (view is not null)
                ContentGrid.Children.Add(view);
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}


