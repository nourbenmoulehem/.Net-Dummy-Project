using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Domain
{
    public class Passenger
    {
        public DateTime BirthDate { get; set; }
        public String PassportNumber { get; set; }
        public String EmailAdress { get; set; }
        public String FirstName { get; set; }
        public String LastName { get; set; }
        public String TelNumber { get; set; }
        public IList<Flight> Flights { get; set; } // prop de navigation: permet de naviguer men entite a une autre entitie

        public override string ToString()
        {
            return $"Passenger: {FirstName} {LastName}, Passport Number: {PassportNumber}, Email: {EmailAdress}, Tel: {TelNumber}, Birth Date: {BirthDate.ToShortDateString()}";
        }


        // GetPromotion pour les autres: automatiquement inherits it as it is
        public virtual int GetPromotion()
        {
            return (Flights?.Count) ?? 0;
        }

    }
}
