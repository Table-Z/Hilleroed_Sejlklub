using Core_lib.ErrorHandler.Trip_Exception;
using Core_lib.Models;
using Core_lib.Repo;

Console.WriteLine("Hello, World!");

//BoatType boatType = new BoatType(1, "TERA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no");
//BoatState boatState = new BoatState(1, "no", State.Available);
//Boat boat = new Boat(1,boatType, "dontknow", "Irealldontknow",boatState);



//Trip trip1 = new Trip(boat, new DateOnly(2026, 12, 10), new DateTime(2026, 12, 10, 8, 0, 0), new DateTime(2026, 12, 10, 10, 0, 0));

//TripRepo trip = new TripRepo();


//Trip trip1 = new Trip(
//                new Boat(1,
//                    new BoatType(1, "TERA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no"), "AAA1234", "Irealldontknow",
//                        new BoatState(1, "no", State.Available)),
//                new DateOnly(2026, 12, 10), new DateTime(2026, 12, 10, 8, 0, 0), new DateTime(2026, 12, 10, 10, 0, 0)
//                );

//trip.Add(trip1);
//try
//{
//    trip.Add(trip1);

//}
//catch (DuplicateTripException e)
//{

//    Console.WriteLine(e.Message); 
//}
