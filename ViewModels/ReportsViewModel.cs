using AnimalShelter.Commands;
using AnimalShelter.Data;
using AnimalShelter.Models;
using AnimalShelter.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace AnimalShelter.ViewModels
{
    public class ReportsViewModel : ViewModelBase
    {
        private readonly AnimalRepository _animalRepo = new();
        private readonly AdoptionRepository _adoptionRepo = new();
        private readonly AdopterRepository _adopterRepo = new();

        private int _totalAnimals;
        private int _totalAdoptions;
        private decimal _totalIncome;
        private string _mostPopularSpecies = "";
        private ObservableCollection<AdoptionSummary> _adoptionSummary = new();

        public int TotalAnimals
        {
            get => _totalAnimals;
            set => SetProperty(ref _totalAnimals, value);
        }

        public int TotalAdoptions
        {
            get => _totalAdoptions;
            set => SetProperty(ref _totalAdoptions, value);
        }

        public decimal TotalIncome
        {
            get => _totalIncome;
            set => SetProperty(ref _totalIncome, value);
        }

        public string MostPopularSpecies
        {
            get => _mostPopularSpecies;
            set => SetProperty(ref _mostPopularSpecies, value);
        }

        public ObservableCollection<AdoptionSummary> AdoptionSummary
        {
            get => _adoptionSummary;
            set => SetProperty(ref _adoptionSummary, value);
        }

        public ICommand LoadCommand { get; }
        public ICommand ExportCommand { get; }

        public ReportsViewModel()
        {
            LoadCommand = new RelayCommand(async _ => await LoadReportsAsync());
            ExportCommand = new RelayCommand(async _ => await ExportAsync());
            _ = LoadReportsAsync();
        }

        public async Task LoadReportsAsync()
        {
            try
            {
                var animals = await _animalRepo.GetAllAsync();
                var adoptions = await _adoptionRepo.GetAllAsync();
                var adopters = await _adopterRepo.GetAllAsync();

                // Statistics
                TotalAnimals = animals.Count();
                TotalAdoptions = adoptions.Count();
                TotalIncome = adoptions.Sum(a => a.TaxaAchitata);

                // Most popular species
                MostPopularSpecies = animals
                    .GroupBy(a => a.Specie)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault()?.Key ?? "N/A";

                // Adoption summary per adopter
                var summary = adopters
                    .Select(adopter => new AdoptionSummary
                    {
                        AdopterName = $"{adopter.Nume} {adopter.Prenume}",
                        AdoptionsCount = adoptions.Count(a => a.IdAdoptator == adopter.IdAdoptator),
                        TotalFees = adoptions
                            .Where(a => a.IdAdoptator == adopter.IdAdoptator)
                            .Sum(a => a.TaxaAchitata)
                    })
                    .OrderByDescending(s => s.TotalFees)
                    .ToList();

                AdoptionSummary = new ObservableCollection<AdoptionSummary>(summary);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea rapoartelor: {ex.Message}", "Eroare", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ExportAsync()
        {
            try
            {
                var animals = (await _animalRepo.GetAllAsync()).ToList();
                var adoptions = (await _adoptionRepo.GetAllAsync()).ToList();
                var adopters = (await _adopterRepo.GetAllAsync()).ToList();

                // Save file dialog
                var sfd = new System.Windows.Forms.SaveFileDialog
                {
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                    DefaultExt = "txt",
                    FileName = $"Raport_Adapost_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
                };

                if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    ExportService.ExportToTxt(sfd.FileName, animals, adopters, adoptions);
                    MessageBox.Show($"Raport exportat cu succes la:\n{sfd.FileName}", "Succes", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la export: {ex.Message}", "Eroare", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class AdoptionSummary
    {
        public string AdopterName { get; set; } = "";
        public int AdoptionsCount { get; set; }
        public decimal TotalFees { get; set; }
    }
}

