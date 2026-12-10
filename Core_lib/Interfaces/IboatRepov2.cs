using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    public interface IBoatRepov2
    {
        bool Create(Boat boat);
        Boat? Read(int Boatid);
        bool Update(int id, string name, string description, double maxCleareance);
        bool Delete(int id);
        bool Deletev2(string HIN);
        Boat? SearchBoats(int id);
        Boat? Searchboat(string name);
        void Printbåde();
        List<Boat> SearchByState(State state);
    }

}
  
