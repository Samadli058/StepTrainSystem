using System.ComponentModel.DataAnnotations;

namespace StepAcademyTest2.Entities
{
    public class City
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        public int RegionId { get; set; }
        public virtual Region Region { get; set; }
    }
}