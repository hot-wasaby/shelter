using AnimalShelter.Models;
using AnimalShelter.Commands;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class AddEditAnimalViewModel : ViewModelBase
    {
        public Animal Animal { get; }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditAnimalViewModel()
        {
            Animal = new Animal { StatusAdoptie = "Disponibil" };
            OkCommand = new RelayCommand(_ => OnOk());
            CancelCommand = new RelayCommand(_ => OnCancel());
        }

        public AddEditAnimalViewModel(Animal existing) : this()
        {
            Animal.IdAnimal = existing.IdAnimal;
            Animal.Nume = existing.Nume;
            Animal.Specie = existing.Specie;
            Animal.Rasa = existing.Rasa;
            Animal.Varsta = existing.Varsta;
            Animal.StatusAdoptie = existing.StatusAdoptie;
        }

        private void OnOk()
        {
            if (string.IsNullOrWhiteSpace(Animal.Nume) || 
                string.IsNullOrWhiteSpace(Animal.Specie) || 
                string.IsNullOrWhiteSpace(Animal.Rasa) ||
                Animal.Varsta <= 0)
            {
                System.Windows.MessageBox.Show("Toate câmpurile sunt obligatorii și vârsta trebuie să fie > 0!", "Validare", 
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

