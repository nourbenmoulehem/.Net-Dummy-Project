using AM.Core.Domain;

namespace AM.Core.Extensions
{
    public static class FlightExtensions
    {
        /* methode etendre une classe, ecrit en dehors de la classe, 9oul 3lina aana string class o n7eb nzid method mathalan tchoufli kenou email wala le, bch nzidou isEmail, nestaamlouha where we want, and therefore remove redundancy il faut que la classe soit statique*/
        public static int GetDelay(Flight flight)
        {
            int expectedArrival = flight.Departure + flight.EstimatedDuration;
            return flight.EffectiveArrival - expectedArrival;
        }
    }
}
