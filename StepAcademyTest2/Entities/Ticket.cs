using System.ComponentModel.DataAnnotations;

namespace StepAcademyTest2.Entities
{
    public class Ticket
    {
        public int Id { get; set; }
        [Required]
        public string? SeatNumber { get; set; }
        public decimal Price { get; set; }

        public int TravelId { get; set; }
        public virtual Travel Travel { get; set; }
    }
}