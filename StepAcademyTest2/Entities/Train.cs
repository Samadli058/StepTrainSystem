using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StepAcademyTest2.Entities
{
    public class Train
    {
        public int Id { get; set; }
        [Required]
        public string? TrainNumber { get; set; }
        public int Capacity { get; set; }
        public virtual ICollection<Travel> Travels { get; set; }

        public Train()
        {
            Travels = new List<Travel>();
        }
    }
}