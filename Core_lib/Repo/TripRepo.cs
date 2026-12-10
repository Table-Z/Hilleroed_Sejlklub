using Core_lib.ErrorHandler.Trip_Exception;
using Core_lib.Interfaces;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Repo
{
    public class TripRepo : ITripsRepo
    {
        private int _nextId = 1;
        private readonly List<Trip> _trips = new();
        public Trip Add(Trip trip)
        {
            if (trip == null) 
                throw new TripNotInitializedException();
            if (_trips.Contains(trip))
                throw new DuplicateTripException(trip);
            trip.Id = _nextId++;
            _trips.Add(trip);
            return trip;
        }

        public List<Trip> GetAll()
        {
            return _trips;
        }

        public Trip GetById(int id)
        {
            foreach (Trip trip in _trips) 
            {
                if (trip.Id == id)
                {
                    return trip;
                }
            }
            throw new TripNotFoundException(id);
        }

        public List<Trip> GetByday(DateOnly day)
        {
            //tænker det kunne være en ting som skal tjekke men tror også man skal kunne får tur på en dag i fortiden
            //if (day < DateOnly.FromDateTime(DateTime.Today)) throw new TripDayInThePast();
            if (day < new DateOnly(2026, 12, 8)) throw new TripDayInThePast();

            List<Trip> temp = new List<Trip>();
            foreach (Trip trip in _trips)
            {
                if (trip.Day == day)
                {
                    temp.Add(trip);
                }
            }
            return temp;
        }
        public List<Trip> GetFromDay(DateOnly day)
        {
            //if (day < DateOnly.FromDateTime(DateTime.Today)) throw new TripDayInThePast();
            if (day < new DateOnly(2026, 12, 8)) throw new TripDayInThePast();

            List<Trip> temp = new List<Trip>();
            foreach (Trip trip in _trips)
            {
                if (trip.Day >= day)
                {
                    temp.Add(trip);
                }
            }
            return temp;
        }
        public List<Trip> GetUpToDay(DateOnly day)
        {
            //if (day < DateOnly.FromDateTime(DateTime.Today)) throw new TripDayInThePast();
            if (day < new DateOnly(2026, 12, 8)) throw new TripDayInThePast();

            List<Trip> temp = new List<Trip>();
            foreach (Trip trip in _trips)
            {
                //tænker kun det dag som man kan tage tilmelde sig 
                if (trip.Day <= day && trip.Day < DateOnly.FromDateTime(DateTime.Today))
                {
                    temp.Add(trip);
                }
            }
            return temp;
        }

        public List<Trip> GetFromDayIncludingPast(DateOnly day)
        {
            List<Trip> temp = new List<Trip>();
            foreach (Trip trip in _trips)
            {
                if (trip.Day >= day)
                {
                    temp.Add(trip);
                }
            }
            return temp;
        }

        public void Remove(Trip trip)
        {
            if (trip == null) throw new TripNotInitializedException();
            if (!_trips.Remove(trip)) throw new TripNotFoundException($"{trip.Id} do not exist.");

        }

        public void RemoveById(int id)
        {
            for (int i = 0; i < _trips.Count; i++)
            {
                if (_trips[i].Id == id)
                {
                    _trips.RemoveAt(i);
                    return;
                }
            }
            throw new TripNotFoundException(id);
        }

        public void Update(int id, Trip trip)
        {
            if(trip == null) throw new TripNotInitializedException();
            for (int i = 0; i < _trips.Count; i++)
            {
                if (_trips[i].Id == id)
                {
                    _trips[i] = trip;
                    return;
                }
            }
            throw new TripNotFoundException(id);
        }
    }
}
