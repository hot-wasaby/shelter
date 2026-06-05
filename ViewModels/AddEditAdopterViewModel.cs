using AnimalShelter.Commands;
using AnimalShelter.Models;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class AddEditAdopterViewModel : ViewModelBase
    {
        private Adoptator _adopter;

        public Adoptator Adopter
        {
            get => _adopter;
            set => SetProperty(ref _adopter, value);
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditAdopterViewModel()
        {
            _adopter = new Adoptator();
            OkCommand = new RelayCommand(_ => OnOk());
            CancelCommand = new RelayCommand(_ => OnCancel());
        }

        public AddEditAdopterViewModel(Adoptator existing) : this()
        {
            _adopter.IdAdoptator = existing.IdAdoptator;
            _adopter.Nume = existing.Nume;
            _adopter.Prenume = existing.Prenume;
            _adopter.Telefon = existing.Telefon;
            _adopter.Email = existing.Email;
        }

        private void OnOk()
        {
            if (string.IsNullOrWhiteSpace(Adopter.Nume) ||
                string.IsNullOrWhiteSpace(Adopter.Prenume) ||
                string.IsNullOrWhiteSpace(Adopter.Email))
            {
                System.Windows.MessageBox.Show("Nume, prenume și email sunt obligatorii!", "Validare",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            if (!IsValidEmail(Adopter.Email))
            {
                System.Windows.MessageBox.Show("Formatul email-ului este invalid!", "Validare",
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

        private bool IsValidEmail(string email)
        {
            try
            {
                var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }
    }
}
