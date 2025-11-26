using AM.Core.Domain;

namespace AM.Core.Services
{
    public class FlightService : IFlightService
    {
        public IList<Flight> Flights { get; set; }

        //public IList<DateTime> GetFlightDate(string destination)
        //{
        //    IList<DateTime> flightDates = new List<DateTime>();

        //    foreach (var flight in Flights)
        //    {
        //        if (flight.Destination == destination)
        //        {
        //            flightDates.Add(flight.FlightDate);
        //        }
        //    }
        //    return flightDates;
        //}


        public IList<DateTime> GetFlightDate(string destination)
        {
            return (from flight in Flights
                   where flight.Destination == destination
                   select flight.FlightDate).ToList();
        } // akther optimized with LINQ

        public IList<Flight> ShowFlightDetails(string destination)
        {
            return (from flight in Flights 
                    where flight.Destination == destination
                    orderby flight.FlightDate
                    select flight).ToList();
        }

        public int GetWeeklyFlightNumber(DateTime startDate)
        {
            return (from flight in Flights
                    where flight.FlightDate >= startDate && flight.FlightDate < startDate.AddDays(7)
                    select flight).Count();
        }

    }
}
