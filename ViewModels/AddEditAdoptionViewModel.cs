using AnimalShelter.Commands;
using AnimalShelter.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class AddEditAdoptionViewModel : ViewModelBase
    {
        private Adoptie _adoption;
        private Animal? _selectedAnimal;
        private Adoptator? _selectedAdopter;

        public ObservableCollection<Animal> Animals { get; }
        public ObservableCollection<Adoptator> Adopters { get; }

        public Adoptie Adoption
        {
            get => _adoption;
            set => SetProperty(ref _adoption, value);
        }

        public Animal? SelectedAnimal
        {
            get => _selectedAnimal;
            set
            {
                if (SetProperty(ref _selectedAnimal, value) && value != null)
                {
                    Adoption.IdAnimal = value.IdAnimal;
                }
            }
        }

        public Adoptator? SelectedAdopter
        {
            get => _selectedAdopter;
            set
            {
                if (SetProperty(ref _selectedAdopter, value) && value != null)
                {
                    Adoption.IdAdoptator = value.IdAdoptator;
                }
            }
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditAdoptionViewModel(List<Animal> animals, List<Adoptator> adopters)
        {
            _adoption = new Adoptie
            {
                DataAdoptie = DateTime.Now,
                TaxaAchitata = 150m
            };

            Animals = new ObservableCollection<Animal>(animals);
            Adopters = new ObservableCollection<Adoptator>(adopters);

            OkCommand = new RelayCommand(_ => OnOk());
            CancelCommand = new RelayCommand(_ => OnCancel());
        }

        private void OnOk()
        {
            if (SelectedAnimal == null || SelectedAdopter == null)
            {
                System.Windows.MessageBox.Show("Selecteaza un animal și un adoptator!", "Validare",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            if (Adoption.TaxaAchitata <= 0)
            {
                System.Windows.MessageBox.Show("Taxa adoptie trebuie să fie > 0!", "Validare",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            CloseWindow(true);
        }

        private void OnCancel()
        {
            CloseWindow(false);
        }

        private void CloseWindow(bool result)
        {
            if (System.Windows.Application.Current.Windows.Count > 0)
            {
                foreach (System.Windows.Window w in System.Windows.Application.Current.Windows)
                {
                    if (w.DataContext == this)
                    {
                        w.DialogResult = result;
                        w.Close();
                        break;
                    }
                }
            }
        }
    }
}
