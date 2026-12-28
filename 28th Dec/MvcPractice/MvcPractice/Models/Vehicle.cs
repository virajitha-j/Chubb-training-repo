namespace MvcPractice.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = "";
        public string ModelName { get; set; } = "";
        public int ManufacturingYear { get; set; }
        public int Price { get; set; }
    }
}
