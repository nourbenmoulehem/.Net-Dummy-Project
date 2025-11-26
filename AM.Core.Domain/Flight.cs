using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Domain
{
    public class Flight
    {
        public String Destination { get; set; }
        public int Departure { get; set; }

        public DateTime FlightDate { get; set; }
        public int FlightId { get; set; }
        public int EffectiveArrival { get; set; }
        public int EstimatedDuration { get; set; }
        public Plane Plane { get; set; }
        public IList<Passenger> Passengers { get; set; }

        public override string ToString()
        {

            var sb = new StringBuilder();
            for (int i = 0; i < Passengers.Count; i++)
            {
                Console.WriteLine(Passengers[i].ToString());
                sb.Append(", ");
                sb.Append(Passengers[i].ToString());
                sb.AppendLine("******* end passenger ******* ");
            }

            var passengersInfo = sb.ToString();

            String planeInfo = Plane != null ? Plane.ToString() : "No plane assigned";

            return $"Flight to {Destination}, Departure: {Departure}, Flight Date: {FlightDate.ToShortDateString()}, Estimated Duration: {EstimatedDuration} minutes, passengers: {passengersInfo}, planeInfo: {planeInfo}";
        }

        // thought about this but hmmm ?
        public delegate int waistedTime(int a, int b);

        waistedTime wastedTime = delegate (int x, int y)
        {
            return x - y;
        };

        // a.

        //public int CheckLostTime(Flight flight)
        //{

        //    return wastedTime(flight.Departure + flight.EffectiveArrival, flight.EstimatedDuration);
        //}

        // b.
        public int CheckLostTime()
        {
            return wastedTime(this.Departure + this.EffectiveArrival, this.EstimatedDuration);
        }

        // c. 
        public int CheckLostTime(Flight flight = null) // flight = null : cest un param optionnel 
        {
            Flight flightExists = flight ?? this; // ken flight li en param is null nwaliw ne5dmou aal objet this

            return wastedTime(flightExists.Departure + flightExists.EffectiveArrival, flight.EstimatedDuration);

        }
    }
}
