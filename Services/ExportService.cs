using AnimalShelter.Models;
using System.IO;
using System.Text;

namespace AnimalShelter.Services
{
    public static class ExportService
    {
        public static void ExportToTxt(string filePath, List<Animal> animals, List<Adoptator> adopters, List<Adoptie> adoptions)
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    writer.WriteLine("╔════════════════════════════════════════════════════════════════╗");
                    writer.WriteLine("║     RAPORT ADĂPOST DE ANIMALE - SISTEM EVIDENȚĂ              ║");
                    writer.WriteLine("║                    " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "                           ║");
                    writer.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                    writer.WriteLine();

                    // Summary
                    writer.WriteLine("📊 SUMMAR STATISTICI");
                    writer.WriteLine("─────────────────────────────────────────────────────────────");
                    writer.WriteLine($"Total Animale:          {animals.Count}");
                    writer.WriteLine($"Total Adopții:          {adoptions.Count}");
                    writer.WriteLine($"Venit Total:            {adoptions.Sum(a => a.TaxaAchitata):C}");
                    writer.WriteLine($"Specie Populară:        {GetMostPopularSpecies(animals)}");
                    writer.WriteLine();

                    // Animals
                    writer.WriteLine("🐾 LISTA ANIMALE");
                    writer.WriteLine("─────────────────────────────────────────────────────────────");
                    writer.WriteLine("{0,-5} | {1,-20} | {2,-15} | {3,-20} | {4,-3} | {5,-15}", 
                        "ID", "Nume", "Specie", "Rasa", "Vâr", "Status");
                    writer.WriteLine(new string('─', 100));

                    foreach (var animal in animals.OrderBy(a => a.IdAnimal))
                    {
                        writer.WriteLine("{0,-5} | {1,-20} | {2,-15} | {3,-20} | {4,-3} | {5,-15}",
                            animal.IdAnimal,
                            animal.Nume,
                            animal.Specie,
                            animal.Rasa,
                            animal.Varsta,
                            animal.StatusAdoptie);
                    }
                    writer.WriteLine();

                    // Adopters
                    writer.WriteLine("👥 LISTA ADOPTATORI");
                    writer.WriteLine("─────────────────────────────────────────────────────────────");
                    writer.WriteLine("{0,-5} | {1,-20} | {2,-20} | {3,-15} | {4,-30}",
                        "ID", "Nume", "Prenume", "Telefon", "Email");
                    writer.WriteLine(new string('─', 115));

                    foreach (var adopter in adopters.OrderBy(a => a.IdAdoptator))
                    {
                        writer.WriteLine("{0,-5} | {1,-20} | {2,-20} | {3,-15} | {4,-30}",
                            adopter.IdAdoptator,
                            adopter.Nume,
                            adopter.Prenume,
                            adopter.Telefon ?? "N/A",
                            adopter.Email);
                    }
                    writer.WriteLine();

                    // Adoptions
                    writer.WriteLine("📋 LISTA ADOPȚII");
                    writer.WriteLine("─────────────────────────────────────────────────────────────");
                    writer.WriteLine("{0,-5} | {1,-10} | {2,-10} | {3,-15} | {4,-15}",
                        "ID", "IdAnimal", "IdAdoptat", "Data", "Taxa");
                    writer.WriteLine(new string('─', 80));

                    foreach (var adoption in adoptions.OrderByDescending(a => a.DataAdoptie))
                    {
                        writer.WriteLine("{0,-5} | {1,-10} | {2,-10} | {3,-15} | {4,-15}",
                            adoption.IdAdoptie,
                            adoption.IdAnimal,
                            adoption.IdAdoptator,
                            adoption.DataAdoptie.ToString("dd/MM/yyyy"),
                            adoption.TaxaAchitata.ToString("C"));
                    }
                    writer.WriteLine();
                    writer.WriteLine("╔════════════════════════════════════════════════════════════════╗");
                    writer.WriteLine("║                    FIN RAPORT                                ║");
                    writer.WriteLine("╚════════════════════════════════════════════════════════════════╝");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Eroare la export TXT: {ex.Message}", ex);
            }
        }

        private static string GetMostPopularSpecies(List<Animal> animals)
        {
            return animals
                .GroupBy(a => a.Specie)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? "N/A";
        }
    }
}
