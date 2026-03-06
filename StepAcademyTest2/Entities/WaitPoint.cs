using System;
using System.ComponentModel.DataAnnotations;

namespace StepAcademyTest2.Entities
{
    public class WaitPoint
    {
        public int Id { get; set; }
        [Required]
        public string? StationName { get; set; }
        public DateTime ArrivalTime { get; set; }

        public int TravelId { get; set; }
        public virtual Travel Travel { get; set; }
    }
}