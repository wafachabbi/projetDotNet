// See https://aka.ms/new-console-template for more information
using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Services;
using AM.Infrastructure;

//Console.WriteLine("Hello, World!");
//Passenger passenger = new Passenger();
//passenger.FirstName = "Chabbi";
//passenger.LastName = "Wafa";
//passenger.EmailAddress = "Wafa.CHABBI@esprit.tn";
//Console.WriteLine("-----Passenger-----");
//Console.WriteLine(passenger.ToString());

//Plane plane1 = new Plane();
//plane1.Capacity = 200;
//plane1.ManufactureDate = new DateTime(2025, 09, 15);
//plane1.PlaneType = PlaneType.Airbus;
//plane1.PlaneId = 1;

//Plane plane2 = new Plane();

////intialiseur d'objet 
//Plane plane3 = new Plane 
//{
//    PlaneId = 3,
//    Capacity = 300,
//    ManufactureDate = new DateTime(2025, 09, 15),

//};

//Console.WriteLine("-----Plane3-----");
//Console.WriteLine(plane3.ToString());

//FlightMethods fm = new FlightMethods 
// {
//    Flights =TestData.listFlights 
// };

//Console.WriteLine("-----Atelier3-question1-----");
//foreach (var item in fm.GetFlightDates("Paris"))
//{
//    Console.WriteLine(item.ToString());
//}

//Console.WriteLine("-----Atelier3-question2-ShowFlightDetails-----");
//fm.ShowFlightDetails(TestData.BoingPlane);
//Console.WriteLine("-----Atelier3-question9-ShowFlightDetails-----");
//fm.FlightDetailsDel(TestData.BoingPlane);

//Console.WriteLine("-----Atelier3-question3-ProgrammedFlightNumber-----");
//Console.WriteLine(fm.ProgrammedFlightNumber(new DateTime(2022,01,01)));

//Console.WriteLine("-----Atelier3-question4-DurationAverage-----");
//Console.WriteLine(fm.DurationAverage("Paris"));
//Console.WriteLine("-----Atelier3-question9-DurationAverage-----");
//Console.WriteLine(fm.DurationAverageDel("Paris"));

//Console.WriteLine("-----Atelier3-question5-OrderedDurationFlights-----");
//foreach (var item in fm.OrderedDurationFlights())
//{
//    Console.WriteLine(item.ToString());
//}

//Console.WriteLine("-----Atelier3-question6-SeniorTravellers-----");
//foreach (var item in fm.SeniorTravellers(TestData.flight1))
//{
//    Console.WriteLine(item.ToString());
//}

//Console.WriteLine("-----Atelier3-question7-DestinationGroupedFlights-----");
//foreach (var g in fm.DestinationGroupedFlights())
//{
//    Console.WriteLine("Destination " + g.Key);
//    foreach (var f in g)
//    {
//        Console.WriteLine("Décollage : " + f.FlightDate);
//    }
//}
AMContext AM=new AMContext();
//AM.Flights.Add(TestData.flight6);
//AM.SaveChanges();
//Console.WriteLine("-----OK-------");
Console.WriteLine("Capacity = " 
    +AM.Flights.First().MyPlane.Capacity);