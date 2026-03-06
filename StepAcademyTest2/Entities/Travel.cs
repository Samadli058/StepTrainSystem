using System;
using System.Collections.Generic;

namespace StepAcademyTest2.Entities
{
    public class Travel
    {
        public int Id { get; set; }
        public DateTime DepartureTime { get; set; }

        public int TrainId { get; set; }
        public virtual Train Train { get; set; }

        public int DriverId { get; set; }
        public virtual Driver Driver { get; set; }

        public virtual ICollection<WaitPoint> WaitPoints { get; set; }
        public virtual ICollection<Ticket> Tickets { get; set; }

        public Travel()
        {
            WaitPoints = new List<WaitPoint>();
            Tickets = new List<Ticket>();
        }
    }
}