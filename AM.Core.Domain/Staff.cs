using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Domain
{
    public class Staff : Passenger
    {
        public DateTime EmploymentDate { get; set; }
        public String Function { get; set; }
        public int Salary { get; set; }

        public override string ToString() { 
            return $" {base.ToString()}, Function: {Function}, Salary: {Salary}, Employment Date: {EmploymentDate.ToShortDateString()}";
        } // base.tostring: call ToString in mother class (super class)


        public override int GetPromotion()
        {
            return Flights.Count() + (DateTime.Now.Year - EmploymentDate.Year);
        }
    }
}
