using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    public interface ITripsRepo
    {
        public void Add(Trip trip);
        public Trip GetById(int id);
        public List<Trip> GetAll();
        public void Update(int id,Trip trip);
        public void Remove(Trip trip);
        public void RemoveById(int id);

    }
}
