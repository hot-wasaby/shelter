using AnimalShelter.Commands;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class NavigationViewModel : ViewModelBase
    {
        private string _currentView = "AnimalsView";

        public string CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public ICommand NavigateCommand { get; }

        public NavigationViewModel()
        {
            NavigateCommand = new RelayCommand<string>(Navigate);
        }

        private void Navigate(string? viewName)
        {
            if (!string.IsNullOrEmpty(viewName))
            {
                CurrentView = viewName;
            }
        }
    }
}
