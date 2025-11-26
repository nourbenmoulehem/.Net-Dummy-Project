using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Domain
{
    public class Plane
    {
        public int Capacity { get; set; }
        public DateTime ManufacturerDate { get; set; }
        public int PlaneId { get; set; }
        public PlaneType PlaneType { get; set; }

        public DateTime? StartDate
        {
            get
            {
                return Flights?.First()?.FlightDate; // correction prof: return Flights.Min(f => f.FlightDate);
            }
        }
        public IList<Flight> Flights { get; set; }

        public override String ToString() { 
            return $"Plane Type: {PlaneType}, Capacity: {Capacity}, Manufacturer Date: {ManufacturerDate.ToShortDateString()}";
        }

        /* question 8: constructeur parametree */
        public Plane (PlaneType pt, int capacity, DateTime date)
        {
            Capacity = capacity ;
            this.ManufacturerDate = date ;
            this.PlaneType = pt;
        }

        public Plane ()
        {

        }


    }
}
