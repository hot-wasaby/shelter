using AnimalShelter.Commands;
using AnimalShelter.Data;
using AnimalShelter.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class AdoptionsViewModel : ViewModelBase
    {
        private readonly AdoptionRepository _adoptionRepo = new();
        private readonly AnimalRepository _animalRepo = new();
        private readonly AdopterRepository _adopterRepo = new();

        private ObservableCollection<Adoptie> _adoptions = new();
        private ObservableCollection<Animal> _animals = new();
        private ObservableCollection<Adoptator> _adopters = new();
        private Adoptie? _selectedAdoption;

        public ObservableCollection<Adoptie> Adoptions
        {
            get => _adoptions;
            set => SetProperty(ref _adoptions, value);
        }

        public ObservableCollection<Animal> Animals
        {
            get => _animals;
            set => SetProperty(ref _animals, value);
        }

        public ObservableCollection<Adoptator> Adopters
        {
            get => _adopters;
            set => SetProperty(ref _adopters, value);
        }

        public Adoptie? SelectedAdoption
        {
            get => _selectedAdoption;
            set => SetProperty(ref _selectedAdoption, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public AdoptionsViewModel()
        {
            AddCommand = new RelayCommand(async _ => await AddAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedAdoption != null);
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());

            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            try
            {
                var adoptions = await _adoptionRepo.GetAllAsync();
                var animals = await _animalRepo.GetAllAsync();
                var adopters = await _adopterRepo.GetAllAsync();

                Adoptions = new ObservableCollection<Adoptie>(adoptions.OrderByDescending(a => a.DataAdoptie));
                Animals = new ObservableCollection<Animal>(animals.Where(a => a.StatusAdoptie == "Disponibil"));
                Adopters = new ObservableCollection<Adoptator>(adopters);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea adopțiilor: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task AddAsync()
        {
            var vm = new AddEditAdoptionViewModel(Animals.ToList(), Adopters.ToList());
            var wnd = new Views.AddEditAdoptionWindow { DataContext = vm };
            if (wnd.ShowDialog() == true)
            {
                try
                {
                    if (await _adoptionRepo.IsDuplicateAsync(vm.Adoption.IdAnimal, vm.Adoption.IdAdoptator))
                    {
                        MessageBox.Show("Această adopție deja există!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (vm.Adoption.TaxaAchitata <= 0)
                    {
                        MessageBox.Show("Taxa adoptie trebuie să fie > 0!", "Eroare", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Actualizez status animal
                    var animal = await _animalRepo.GetByIdAsync(vm.Adoption.IdAnimal);
                    if (animal != null)
                    {
                        animal.StatusAdoptie = "Adoptat";
                        await _animalRepo.UpdateAsync(animal);
                    }

                    await _adoptionRepo.AddAsync(vm.Adoption);
                    await LoadAsync();
                    MessageBox.Show("Adopție creată cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la crearea adopției: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedAdoption == null) return;
            var res = MessageBox.Show("Ești sigur că dorești să anulezi această adopție?",
                "Confirmare anulare", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    // Reverts animal status
                    var animal = await _animalRepo.GetByIdAsync(SelectedAdoption.IdAnimal);
                    if (animal != null)
                    {
                        animal.StatusAdoptie = "Disponibil";
                        await _animalRepo.UpdateAsync(animal);
                    }

                    await _adoptionRepo.DeleteAsync(SelectedAdoption.IdAdoptie);
                    await LoadAsync();
                    MessageBox.Show("Adopție anulată cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la anularea adopției: {ex.Message}", "Eroare", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
