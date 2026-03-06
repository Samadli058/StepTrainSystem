using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StepAcademyTest2.Entities
{
    public class Driver
    {
        public int Id { get; set; }
        [Required]
        public string? FullName { get; set; }
        public virtual ICollection<Travel> Travels { get; set; }

        public Driver()
        {
            Travels = new List<Travel>();
        }
    }
}