namespace AnimalShelter.Models
{
    public class Adoptie
    {
        public int IdAdoptie { get; set; }
        public int IdAnimal { get; set; }
        public int IdAdoptator { get; set; }
        public DateTime DataAdoptie { get; set; }
        public decimal TaxaAchitata { get; set; }
    }
}
