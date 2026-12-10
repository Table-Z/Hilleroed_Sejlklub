using Core_lib.ErrorHandler.Trip_Exception;
using Core_lib.Models;
using Core_lib.Repo;

Console.WriteLine("Hello, World!");

//BoatType boatType = new BoatType(1, "TERA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no");
//BoatType boatType2 = new BoatType(2, "aids", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2019, "no");
//BoatState boatState = new BoatState(1, "no", State.Available);
//BoatState boatState2 = new BoatState(2, "no", State.Available);
//Boat boat = new Boat(1,boatType, "den1234", "11111111111111",boatState);
//Boat boat2 = new Boat(2, boatType2, "den4321", "22222222222222", boatState2);
////BoatRepo boatRepo = new BoatRepo();
////boatRepo.Create(boat);
////Console.WriteLine();
////boatRepo.PrintMenu();
////Console.WriteLine();

////var result = boatRepo.SearchByHin("11111111111111");
////Console.WriteLine("Search results:");
////foreach (var b in result)
////{
////    Console.WriteLine(b);
////}
////var noMatch = boatRepo.SearchByHin("99999");
////Console.WriteLine($"Ingen match: {noMatch.Count} både");  // forventer 0
////Console.WriteLine($"Match: {result.Count} både");          // forventer 1
////boatRepo.Delete(1);
////boatRepo.PrintMenu();
//BoatRepov2 boatRepo2 = new BoatRepov2();
//boatRepo2.Create(boat);
//boatRepo2.Create(boat2);
//boatRepo2.Printbåde();
//boatRepo2.Searchboat("TERA");
//boatRepo2.SearchBoats(1);

//var result2 = boatRepo2.SearchByState(boat.BoatState.state);
//Console.WriteLine("Search results:");
//foreach (var b in result2)
//{
//    Console.WriteLine(b);
//}
//var noMatch = boatRepo2.SearchByState(boat.BoatState.state);
//Console.WriteLine($"Ingen match: {noMatch.Count} både");  // forventer 0
//Console.WriteLine($"Match: {result2.Count} både");          // forventer 1
//Console.WriteLine($"vi fandt : {boatRepo2.SearchBoats(1)} både");

//boatRepo2.Delete(1);
//boatRepo2.Printbåde();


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
