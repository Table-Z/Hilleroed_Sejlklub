using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    public interface IBoatRepo
    {
        void Add(Boat boat);
        Boat GetById(int id);
        List<Boat> GetAll();
        List<Boat> SearchByHin(string hin);
        List<Boat> SearchByName(string name);
        List<Boat> SearchByState(State state);
        void Update(int id, Boat boat);
        void Remove(Boat boat);
        void RemoveById(int id);
    }
}