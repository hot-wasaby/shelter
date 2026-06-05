namespace AnimalShelter.Models
{
    public class Animal
    {
        public int IdAnimal { get; set; }
        public string Nume { get; set; } = string.Empty;
        public string Specie { get; set; } = string.Empty;
        public string Rasa { get; set; } = string.Empty;
        public int Varsta { get; set; }
        public string StatusAdoptie { get; set; } = "Disponibil";
    }
}
