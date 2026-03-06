using StepAcademyTest2.DataAccess;
using StepAcademyTest2.Entities;
using Microsoft.EntityFrameworkCore;

namespace StepAcademyTest2
{
    public class Program
    {
        static void Main(string[] args)
        {
            using (var context = new StepDbContext())
            {
               
                if (!context.Regions.Any())
                {
                    var r1 = new Region { Name = "Xirdalan" };
                    var c1 = new City { Name = "Baku", Region = r1 };
                    var c2 = new City { Name = "Sumqayit", Region = r1 };

                    var tr1 = new Train { TrainNumber = "A101", Capacity = 150 };
                    var d1 = new Driver { FullName = "Altun Samadli" };

                    var travel1 = new Travel
                    {
                        DepartureTime = DateTime.Now.AddDays(1),
                        Train = tr1,
                        Driver = d1
                    };

                    var wp1 = new WaitPoint { StationName = "Xirdalan", ArrivalTime = DateTime.Now.AddHours(25), Travel = travel1 };
                    
                    var tkt1 = new Ticket { SeatNumber = "A-12", Price = 15.50m, Travel = travel1 };

                    context.Regions.Add(r1);
                    context.Cities.AddRange(c1, c2);
                    context.Trains.Add(tr1);
                    context.Drivers.Add(d1);
                    context.Travels.Add(travel1);
                    context.WaitPoints.Add(wp1);
                    context.Tickets.Add(tkt1);

                    context.SaveChanges();
                    Console.WriteLine("Melumatlar elave edildi");
                }
                
                Console.WriteLine("\n--- Qatar Siyahisi ---");

                var travelsInfo = from t in context.Travels
                                  select new
                                  {
                                      Id = t.Id,
                                      Time = t.DepartureTime,
                                      TrainNo = t.Train.TrainNumber,
                                      DriverName = t.Driver.FullName,
                                      TicketCount = t.Tickets.Count
                                  };

                foreach (var item in travelsInfo)
                {
                    Console.WriteLine($"ID: {item.Id} | Qatar: {item.TrainNo} | Surucu: {item.DriverName} | Vaxt: {item.Time} | Satilan Bilet: {item.TicketCount}");
                }

                Console.WriteLine("\n--- Regionlar ve Seherler ---");
                
                var regionList = context.Regions.Include(r => r.Cities).ToList();
                foreach (var r in regionList)
                {
                    Console.WriteLine($"Region: {r.Name}");
                    foreach (var city in r.Cities)
                    {
                        Console.WriteLine($"\t-- Seher: {city.Name}");
                    }
                }
            }

            Console.WriteLine("Tesekkurler");
            Console.ReadKey();
        }
    }
}