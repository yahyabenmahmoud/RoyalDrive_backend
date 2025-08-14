using Domain.Common;

namespace Domain.Entities
{
    public class Car : Entity
    {

        public string Brand { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Color { get; set; }
        public string Image { get; set; }
        public bool Availability { get; set; }
        public string Gallery { get; set; }


    }
}
