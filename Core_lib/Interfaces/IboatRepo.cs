using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    public interface IBoatRepo
        {
            void Create(Boat boat);
            List<Boat> Read();
            bool Update(int id, string Newhin, int newyear);
            bool Delete(int id);
            bool Deletev2(string HIN);
            List<Boat> SearchByHin(string HIN);
            void PrintMenu();
            Boat? FindExact(int id);
            List<Boat> SearchByState(State state);

        }
}
