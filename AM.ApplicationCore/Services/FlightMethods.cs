using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Services
{
    public class FlightMethods : IFlightMethods
    {
        public List<Flight> Flights { get; set; }
        = new List<Flight>() { };
        //declare delegue qui prend en parametre Plane et ne retourne rien
        public Action<Plane> FlightDetailsDel;
        //prend en parametre chaine et retourne reel
        public Func<string,double> DurationAverageDel;
        public FlightMethods()
        {
            // FlightDetailsDel = ShowFlightDetails;
            FlightDetailsDel = plane => {
                var req = from f in Flights
                          where f.MyPlane == plane
                          select f;

                foreach (var f in req)
                {
                    Console.WriteLine("La date: " + f.FlightDate
                        + " La destination: " + f.Destination);
                }
            };
            // DurationAverageDel = DurationAverage;
            DurationAverageDel = destination =>
             {
                 var req = from f in Flights
                           where f.Destination == destination
                           select f.EstimatedDuration;

                 return req.Average();

             };
        }
        public List<DateTime> GetFlightDates(string destination)
        {
            var lamdareq = Flights
               .Where(f => f.Destination == destination)
               .Select(f => f.FlightDate);
            return lamdareq.ToList();
            //List<DateTime> result = new List<DateTime>();
            //for (int i = 0; i < Flights.Count; i++)
            //{
            //    if (Flights[i].Destination == destination)
            //        result.Add(Flights[i].FlightDate);
            //}
            //foreach (var flight in Flights)
            //{
            //    if (flight.Destination == destination)
            //        result.Add(flight.FlightDate);
            //}
            //return result;
            //var req = from f in Flights
            //          where f.Destination == destination
            //          select f.FlightDate;

            //return req.ToList(); //req c'est IEnumerable cest pour ca on fait .tolist pour retourner une liste

        }

        public void GetFlights(string filterType, string filterValue)
        {
            switch (filterType)
            {
                case "Destination":
                    foreach (Flight f in Flights)
                    {
                        if (f.Destination.Equals(filterValue))
                            Console.WriteLine(f);
                    }
                    break;
                case "FlightDate":
                    foreach (Flight f in Flights)
                    {
                        if (f.FlightDate == DateTime.Parse(filterValue)) // parse pour filtervalue twali date pas string 
                            Console.WriteLine(f);
                    }
                    break;
                case "EstimatedDuration":
                    foreach (Flight f in Flights)
                    {
                        if (f.EstimatedDuration == double.Parse(filterValue))
                            Console.WriteLine(f);
                    }
                    break;

            }
        }
        public void ShowFlightDetails(Plane plane)
        {
            var req = from f in Flights
                      where f.MyPlane == plane
                      select f;

            foreach (var f in req)
            {
                Console.WriteLine("La date: " + f.FlightDate
                    + " La destination: " + f.Destination);
            }
        }
        public int ProgrammedFlightNumber(DateTime startdate)
        {
            var endDate = startdate.AddDays(7);
            var req = from f in Flights
                      where f.FlightDate >= startdate && f.FlightDate <= endDate
                      select f;
            return req.Count();

        }

        public double DurationAverage(string destination)
        {
            var req = from f in Flights
                      where f.Destination == destination
                      select f.EstimatedDuration;

            return req.Average();

        }

        public List<Flight> OrderedDurationFlights()
        {
            var req = from f in Flights
                      orderby f.EstimatedDuration descending
                      select f;

            return req.ToList();
        }

        //public List<Passenger> SeniorTravellers(Flight flight)
        //{
        //    var req = from Passenger in flight.Passengers
        //              where Passenger is Traveller
        //               orderby Passenger.BirthDate ascending // plus vieille date de naissance = plus âgé
        //               select Passenger;
        //    return req.Take(3).ToList();
        //}

       public  IEnumerable<IGrouping<string, Flight>> DestinationGroupedFlights()
        {
            var req = from f in Flights
                      group f by f.Destination;
            return req.ToList();
        }




    }
}

