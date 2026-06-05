using AnimalShelter.Commands;
using AnimalShelter.Data;
using AnimalShelter.Models;
using AnimalShelter.Views;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class AnimalsViewModel : ViewModelBase
    {
        private readonly AnimalRepository _repo = new AnimalRepository();
        private readonly ObservableCollection<Animal> _all = new ObservableCollection<Animal>();

        public ObservableCollection<Animal> Animals { get; } = new ObservableCollection<Animal>();

        private Animal? _selectedAnimal;
        public Animal? SelectedAnimal
        {
            get => _selectedAnimal;
            set => SetProperty(ref _selectedAnimal, value);
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    Filter();
            }
        }

        private string _speciesFilter = "Toate";
        public string SpeciesFilter
        {
            get => _speciesFilter;
            set
            {
                if (SetProperty(ref _speciesFilter, value))
                    Filter();
            }
        }

        public ObservableCollection<string> SpeciesList { get; } = new ObservableCollection<string> { "Toate" };

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public AnimalsViewModel()
        {
            AddCommand = new RelayCommand(async _ => await AddAsync());
            EditCommand = new RelayCommand(async _ => await EditAsync(), _ => SelectedAnimal != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedAnimal != null);
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());

            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            try
            {
                var items = await _repo.GetAllAsync();
                _all.Clear();
                SpeciesList.Clear();
                SpeciesList.Add("Toate");
                foreach (var a in items)
                {
                    _all.Add(a);
                    if (!string.IsNullOrWhiteSpace(a.Specie) && !SpeciesList.Contains(a.Specie))
                        SpeciesList.Add(a.Specie);
                }
                Filter();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea animalelor: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter()
        {
            Animals.Clear();
            var q = _all.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(SearchText))
                q = q.Where(a => (a.Nume ?? "").ToLower().Contains(SearchText.ToLower()) || 
                                  (a.Rasa ?? "").ToLower().Contains(SearchText.ToLower()));
            if (!string.IsNullOrWhiteSpace(SpeciesFilter) && SpeciesFilter != "Toate")
                q = q.Where(a => a.Specie == SpeciesFilter);
            foreach (var a in q)
                Animals.Add(a);
        }

        private async Task AddAsync()
        {
            var vm = new AddEditAnimalViewModel();
            var wnd = new AddEditAnimalWindow { DataContext = vm };
            if (wnd.ShowDialog() == true)
            {
                try
                {
                    await _repo.AddAsync(vm.Animal);
                    await LoadAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la adăugarea animalului: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task EditAsync()
        {
            if (SelectedAnimal == null) return;
            var vm = new AddEditAnimalViewModel(SelectedAnimal);
            var wnd = new AddEditAnimalWindow { DataContext = vm };
            if (wnd.ShowDialog() == true)
            {
                try
                {
                    await _repo.UpdateAsync(vm.Animal);
                    await LoadAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la editarea animalului: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedAnimal == null) return;
            var res = MessageBox.Show($"Ești sigur că dorești să ștergi animalul '{SelectedAnimal.Nume}'?", 
                "Confirmare ștergere", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    await _repo.DeleteAsync(SelectedAnimal.IdAnimal);
                    await LoadAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la ștergerea animalului: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}

