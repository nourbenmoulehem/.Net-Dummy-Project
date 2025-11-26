using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Domain
{
    public class Traveller : Passenger
    {
        public String HealthInformation { get; set; }
        public String Nationality { get; set; }

        public override String ToString() { 
            return $"Traveller: {FirstName} {LastName}, National {Nationality}, Health Info: {HealthInformation}";
        }



        
}
}
