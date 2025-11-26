// See https://aka.ms/new-console-template for more information
using AM.Core.Domain;

Console.WriteLine("Hello, World!");

Flight flight1 = new Flight
{
    FlightId = 1,
    Destination = "Beja",
    Departure = 1200,
    FlightDate = new DateTime(2024, 12, 25),
    EstimatedDuration = 180,
    Plane = new Plane
    {
        PlaneId = 1,
        Capacity = 150,
        ManufacturerDate = new DateTime(2020, 5, 15),
        PlaneType = PlaneType.Boing
    },
    Passengers = new List<Passenger>
    {
        new Passenger
        {
            FirstName = "John",
            LastName = "Doe",
            PassportNumber = "A12345678",
            EmailAdress = "passenger1@gmail.com"
        }
    }
};

/****** 7 *******/
/* objet Plane non initialisé */
Plane plane1 = new Plane();

/* initialisation des propriétés de l'objet plane1 */
plane1.PlaneId = 2;
plane1.Capacity = 200;
plane1.ManufacturerDate = new DateTime(2019, 3, 10);
plane1.PlaneType = PlaneType.Airbus;
flight1.Plane = plane1;

/* plane avec le constructeur parametree */

Plane plane2 = new Plane
{
    PlaneType = PlaneType.Airbus,
    ManufacturerDate = new DateTime(2020, 5, 15),
    Capacity = 500


};

Console.WriteLine(flight1.ToString());


Console.WriteLine(plane2.ToString());


Staff staff1 = new Staff
{
    FirstName = "Alice",
    LastName = "Smith",
    EmailAdress = "staff1@gmail.com",
    EmploymentDate = new DateTime(2020, 1, 15), // 18 implementation, nahna na5tarou, easiest one is this
    Function = "Pilot",
    Salary = 80000
 };

Console.WriteLine("******* Staff Info *******");

Console.WriteLine(staff1.ToString());



Console.WriteLine("------ Affichage concernant le TP2 -----------");

Passenger pass = new Passenger
{
    FirstName = "Bob",
    LastName = "Johnson",
    PassportNumber = "B98765432",
    EmailAdress = "pass@gmail.com",
    TelNumber = "58746595959"
};

pass.Flights = new List<Flight> { flight1 };

Traveller trav1 = new Traveller
{
    FirstName = "Charlie",
    LastName = "Brown",
    PassportNumber = "B98765432",
    EmailAdress = "pass@gmail.com",
    TelNumber = "58746595959",
    HealthInformation = "Labess 3lih",
    Nationality = "Tunisian"
};

// the one who inherited GetPromotion from Passenger and change it!!!!
Staff staff = new Staff
{
    FirstName = "Eve",
    LastName = "Davis",
    PassportNumber = "C11223344",
    EmailAdress = "staff11@gmail.com",
    TelNumber = "888899989898",
    Function = "Flight Attendant",
    Salary = 60000,
    EmploymentDate = new DateTime(2018, 6, 1)
};


staff.Flights = new List<Flight> { flight1, flight1, flight1 }; 

Console.WriteLine("Get Promotion for Passenger: " + pass.GetPromotion());

Console.WriteLine("Get Promotion for Traveller: " + trav1.GetPromotion());

Console.WriteLine("Get Promotion for Staff: " + staff.GetPromotion());