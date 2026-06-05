using AnimalShelter.Commands;
using AnimalShelter.Data;
using AnimalShelter.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class AdoptersViewModel : ViewModelBase
    {
        private readonly AdopterRepository _repo = new();
        private ObservableCollection<Adoptator> _adopters = new();
        private Adoptator? _selectedAdopter;
        private string _searchText = "";

        public ObservableCollection<Adoptator> Adopters
        {
            get => _adopters;
            set => SetProperty(ref _adopters, value);
        }

        public Adoptator? SelectedAdopter
        {
            get => _selectedAdopter;
            set => SetProperty(ref _selectedAdopter, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    Filter();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public AdoptersViewModel()
        {
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync(), _ => SelectedAdopter != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedAdopter != null);
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());

            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            try
            {
                var items = await _repo.GetAllAsync();
                Adopters = new ObservableCollection<Adoptator>(items);
                Filter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea adoptatarilor: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return;

            var filtered = Adopters
                .Where(a => (a.Nume ?? "").ToLower().Contains(SearchText.ToLower()) ||
                           (a.Prenume ?? "").ToLower().Contains(SearchText.ToLower()) ||
                           (a.Email ?? "").ToLower().Contains(SearchText.ToLower()))
                .ToList();

            Adopters = new ObservableCollection<Adoptator>(filtered);
        }

        private async Task AddAsync()
        {
            var vm = new AddEditAdopterViewModel();
            var wnd = new Views.AddEditAdopterWindow { DataContext = vm };
            if (wnd.ShowDialog() == true)
            {
                try
                {
                    if (await _repo.EmailExistsAsync(vm.Adopter.Email))
                    {
                        MessageBox.Show("Această adresă de email este deja folosită!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    await _repo.AddAsync(vm.Adopter);
                    await LoadAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la adăugarea adoptatorului: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task EditAsync()
        {
            if (SelectedAdopter == null) return;
            var vm = new AddEditAdopterViewModel(SelectedAdopter);
            var wnd = new Views.AddEditAdopterWindow { DataContext = vm };
            if (wnd.ShowDialog() == true)
            {
                try
                {
                    if (await _repo.EmailExistsAsync(vm.Adopter.Email, SelectedAdopter.IdAdoptator))
                    {
                        MessageBox.Show("Această adresă de email este deja folosită!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    await _repo.UpdateAsync(vm.Adopter);
                    await LoadAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la editarea adoptatorului: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedAdopter == null) return;
            var res = MessageBox.Show($"Ești sigur că dorești să ștergi adoptatorului '{SelectedAdopter.Nume} {SelectedAdopter.Prenume}'?",
                "Confirmare ștergere", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    await _repo.DeleteAsync(SelectedAdopter.IdAdoptator);
                    await LoadAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la ștergerea adoptatorului: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
