using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StepAcademyTest2.Entities
{
    public class Region
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        public virtual ICollection<City> Cities { get; set; }

        public Region()
        {
            Cities = new List<City>();
        }
    }
}