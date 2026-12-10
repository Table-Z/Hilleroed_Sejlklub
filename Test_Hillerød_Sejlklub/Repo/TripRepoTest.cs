using Core_lib.ErrorHandler.Trip_Exception;
using Core_lib.Interfaces;
using Core_lib.Models;
using Core_lib.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test_Hillerød_Sejlklub.Repo
{
    [TestClass]
    public class TripRepoTest
    {
        private TripRepo tripRepo;

        [TestInitialize]
        public void Befortest()
        {
            tripRepo = new();
            Trip trip1 = new Trip(
                new Boat(1,
                    new BoatType(1, "TERA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no"), "AAA1234", "Irealldontknow",
                        new BoatState(1, "no", State.Available)),
                new DateOnly(2026, 12, 10), new DateTime(2026, 12, 10, 8, 0, 0), new DateTime(2026, 12, 10, 10, 0, 0)
                );
            Trip trip2 = new Trip(
               new Boat(1,
                   new BoatType(1, "TERA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no"), "AAA1234", "Irealldontknow",
                       new BoatState(1, "no", State.Available)),
               new DateOnly(2026, 12, 11), new DateTime(2026, 12, 10, 15, 0, 0), new DateTime(2026, 12, 10, 17, 0, 0)
               );
            Trip trip3 = new Trip(
               new Boat(2,
                   new BoatType(2, "FEVA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2012, "no"), "AAA1234", "Irealldontknow",
                       new BoatState(1, "no", State.Available)),
               new DateOnly(2026, 12, 9), new DateTime(2026, 12, 10, 11, 0, 0), new DateTime(2026, 12, 10, 14, 0, 0)
               );

            tripRepo.Add(trip1);
            tripRepo.Add(trip2);
            tripRepo.Add(trip3);
        }   

        [TestMethod]
        public void Add_ValidTrip_AddsTrip()
        {
            //Arrange
            Trip trip = new Trip(
               new Boat(4,
                   new BoatType(4, "FEVA2", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2012, "no"), "AAA1234", "Irealldontknow",
                       new BoatState(1, "no", State.Available)),
               new DateOnly(2026, 12, 10), new DateTime(2026, 12, 10, 11, 0, 0), new DateTime(2026, 12, 10, 14, 0, 0)
               );

            //Act
            tripRepo.Add(trip);
            //Assert 
            Assert.HasCount(4, tripRepo.GetAll());
        }

        [TestMethod]
        public void Add_NullTrip_ThrowsTripNotInitializedException()
        {
            //Arrange
            Trip trip = null;
            //Act 
            //Assert
            var mes = Assert.ThrowsExactly<TripNotInitializedException>(() => tripRepo.Add(trip));
            Assert.AreEqual("Trip cannot be null.", mes.Message);
        }

        [TestMethod]
        public void Add_DuplicateTrip_ThrowsDuplicateTripException()
        {
            //Arrange
            Trip trip = new Trip(
                new Boat(1,
                    new BoatType(1, "TERA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no"), "AAA1234", "Irealldontknow",
                        new BoatState(1, "no", State.Available)),
                new DateOnly(2026, 12, 10), new DateTime(2026, 12, 10, 8, 0, 0), new DateTime(2026, 12, 10, 10, 0, 0)
                );
            //Act
            tripRepo.Add(trip);
            //Assert
            var mes = Assert.ThrowsExactly<DuplicateTripException>(() => tripRepo.Add(trip));
            Assert.AreEqual($"A trip with Id {trip.Id} already exists.", mes.Message);
        }

        // GetAll
        [TestMethod]
        public void GetAll_WhenCalled_ReturnsTrips()
        {
            //Arrange
            //Act
            var list = tripRepo.GetAll();
            //Assert
            Assert.IsNotEmpty(list);
            Assert.HasCount(3, list);
        }

        // GetById
        [TestMethod]
        public void GetById_ExistingId_ReturnsTrip()
        {
            //Arrange
            //Act
            var Trip = tripRepo.GetById(1);
            //Assert
            Assert.IsNotNull(Trip);
        }

        [TestMethod]
        public void GetById_NonExistingId_ThrowsTripNotFoundException()
        {
            //Arrange

            //Act

            //Assert
            var mes = Assert.ThrowsExactly<TripNotFoundException>(() => tripRepo.GetById(4));
            Assert.AreEqual("Trip with Id 4 was not found.", mes.Message);
        }

        // GetByday
        [TestMethod]
        public void GetByday_ValidDay_ReturnsMatchingTrips()
        {
            //Arrange
            var day = new DateOnly(2026, 12, 10);
            //Act
            var days = tripRepo.GetByday(day);
            //Assert
            Assert.IsNotEmpty(days);
        }

        [TestMethod]
        public void GetByday_DayInPast_ThrowsTripDayInThePast()
        {
            //Arrange
            var day = new DateOnly(2026, 11, 10);
            //Act
            //Assert
            var mes = Assert.ThrowsExactly<TripDayInThePast>(() => tripRepo.GetByday(day));
            Assert.AreEqual("Day cannot be in the past.", mes.Message);
        }

        // GetFromDay
        [TestMethod]
        public void GetFromDay_ValidDay_ReturnsTripsFromDay()
        {
            //Arrange
            var day = new DateOnly(2026, 12, 10);
            //Act
            //Assert
            Assert.IsNotEmpty(tripRepo.GetFromDay(day));
        }

        [TestMethod]
        public void GetFromDay_DayInPast_ThrowsTripDayInThePast()
        {
            //Arrange
            var day = new DateOnly(2026, 11, 10);
            //Act
            //Assert
            var mes = Assert.ThrowsExactly<TripDayInThePast>(() => tripRepo.GetFromDay(day));
            Assert.AreEqual("Day cannot be in the past.", mes.Message);
        }

        // GetUpToDay
        [TestMethod]
        public void GetUpToDay_ValidDay_ReturnsMatchingTrips()
        {
            //Arrange
            var day = new DateOnly(2026, 12, 10);
            //Act
            var days = tripRepo.GetByday(day);
            //Assert
            Assert.IsNotEmpty(days);
        }

        [TestMethod]
        public void GetUpToDay_DayInPast_ThrowsTripDayInThePast()
        {
            //Arrange
            var day = new DateOnly(2026, 11, 10);
            //Act
            //Assert
            var mes = Assert.ThrowsExactly<TripDayInThePast>(() => tripRepo.GetUpToDay(day));
            Assert.AreEqual("Day cannot be in the past.", mes.Message);
        }

        // GetFromDayIncludingPast
        [TestMethod]
        public void GetFromDayIncludingPast_PastOrFutureDay_ReturnsTripsFromDay()
        {
            //Arrange
            var day = new DateOnly(2026, 12, 8);
            //Act
            var days = tripRepo.GetFromDayIncludingPast(day);
            //Assert
            Assert.IsNotEmpty(days);
        }

        // Remove
        [TestMethod]
        public void Remove_ExistingTrip_RemovesTrip()
        {
            //Arrange
            var trip = tripRepo.GetById(2);
            //Act
            tripRepo.Remove(trip);
            //Assert
            Assert.HasCount(2, tripRepo.GetAll());
        }

        [TestMethod]
        public void Remove_NullTrip_ThrowsTripNotInitializedException()
        {
            //Arrange
            Trip trip = null;
            //Act
            //Assert
            var mes = Assert.ThrowsExactly<TripNotInitializedException>(()=> tripRepo.Remove(trip));
            Assert.AreEqual("Trip cannot be null.", mes.Message);
        }

        [TestMethod]
        public void Remove_NonExistingTrip_ThrowsTripNotFoundException()
        {
            //Arrange
            Trip trip = new Trip(
               new Boat(4,
                   new BoatType(4, "FEVAAAA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2012, "no"), "AAA1234", "Irealldontknow",
                       new BoatState(4, "no", State.Available)),
               new DateOnly(2026, 12, 9), new DateTime(2026, 12, 10, 11, 0, 0), new DateTime(2026, 12, 10, 14, 0, 0)
               );
            //Act
            //Assert
            var mes = Assert.ThrowsExactly<TripNotFoundException>(() => tripRepo.Remove(trip));
            Assert.AreEqual($"{trip.Id} do not exist.", mes.Message);
        }

        // RemoveById
        [TestMethod]
        public void RemoveById_ExistingId_RemovesTrip()
        {
            //Arrange
            //Act
            tripRepo.RemoveById(2);
            //Assert
            Assert.HasCount(2, tripRepo.GetAll());
        }

        [TestMethod]
        public void RemoveById_NonExistingId_ThrowsTripNotFoundException()
        {
            //Arrange

            //Act

            //Assert
            var mes = Assert.ThrowsExactly<TripNotFoundException>(() => tripRepo.RemoveById(4));
            Assert.AreEqual("Trip with Id 4 was not found.", mes.Message);
        }

        // Update
        [TestMethod]
        public void Update_ExistingIdAndValidTrip_UpdatesTrip()
        {
            //Arrange
            Trip trip1 = new Trip(
                new Boat(1,
                    new BoatType(1, "FEVA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no"), "AAA1234", "Irealldontknow",
                        new BoatState(1, "no", State.Available)),
                new DateOnly(2026, 12, 10), new DateTime(2026, 12, 10, 8, 0, 0), new DateTime(2026, 12, 10, 10, 0, 0)
                );
            //Act
            tripRepo.Update(1, trip1);
            var temp = tripRepo.GetAll();
            //Assert
            Assert.AreSame(trip1, tripRepo.GetById(trip1.Id));
            Assert.AreSame(trip1, temp[0]);
        }

        [TestMethod]
        public void Update_NullTrip_ThrowsTripNotInitializedException()
        {
            //Arrange
            Trip trip = null;
            //Act
            //Assert
            var mes = Assert.ThrowsExactly<TripNotInitializedException>(() => tripRepo.Update(1, trip));
            Assert.AreEqual("Trip cannot be null.", mes.Message);
        }

        [TestMethod]
        public void Update_NonExistingId_ThrowsTripNotFoundException()
        {
            //Arrange
            Trip trip1 = new Trip(
                new Boat(1,
                    new BoatType(1, "FEVA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "no"), "AAA1234", "Irealldontknow",
                        new BoatState(1, "no", State.Available)),
                new DateOnly(2026, 12, 10), new DateTime(2026, 12, 10, 8, 0, 0), new DateTime(2026, 12, 10, 10, 0, 0)
                );
            //Act
            //Assert
            var mes = Assert.ThrowsExactly<TripNotFoundException>(() => tripRepo.Update(4, trip1));
            Assert.AreEqual("Trip with Id 4 was not found.", mes.Message);
        }
    }
}
