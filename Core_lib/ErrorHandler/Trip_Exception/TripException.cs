using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.Trip_Exception
{
    public class TripException : Exception
    {
        protected TripException(string message) : base(message) { }
    }

    public class TripNotInitializedException : TripException
    {
        public TripNotInitializedException(string message = "Trip cannot be null.") : base(message) { }
    }

    public class DuplicateTripException : TripException
    {


        public DuplicateTripException(string message) : base(message) { }
        //public DuplicateTripException(Trip trip) : base($"A trip with Id {trip.Id} already exists."){ }
        public DuplicateTripException(Trip trip) : base(BuildMessage(trip)) { }
        private static string BuildMessage(Trip trip)
        {
            if (trip == null)
                return "Cannot create duplicate trip exception because trip is null.";

            return $"A trip with Id {trip.Id} already exists.";
        }
    }

    public class TripNotFoundException : TripException
    {
        public TripNotFoundException(int id) : base($"Trip with Id {id} was not found.") { }
        public TripNotFoundException(string message= "Trip was not found.") : base(message) { }
    }

    public class TripDayInThePast : TripException
    {
        public TripDayInThePast(string message = "Day cannot be in the past.") : base(message) { }
    }
}
