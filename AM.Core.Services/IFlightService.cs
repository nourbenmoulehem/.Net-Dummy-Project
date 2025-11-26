using AM.Core.Domain;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace AM.Core.Services
{
    public interface IFlightService
    {
        IList<DateTime> GetFlightDate(string destination); // par defaut public

        IList<Flight> ShowFlightDetails(string destination);

        int GetWeeklyFlightNumber(DateTime startDate);
    }
}
