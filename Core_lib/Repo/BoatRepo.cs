using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using Core_lib.Models;

namespace Core_lib.Repo
{
    public class CustomerFile
    {
        private readonly List<Boat> Boats = new List<Boat>();

        // Create
        public void Create(Boat boat)
        {
            Boats.Add(boat);
        }

       
        public List<Boat> Read()
        {
            return new List<Boat>(Boats);
        }

        
        public bool Update(int id, string Newhin, int newyear)
        {
            Boat? boat = FindExact(id);
            if (boat == null)
            {
                return false;
            }
            boat.HIN = Newhin;
            boat.BoatType?.BuildYear = newyear;
            return true;
        }

        
        public bool Delete(int id)
        {
            Boat? boat = FindExact(id);
            if (boat == null)
            {
                return false;
            }
            return Boats.Remove(boat);
        }

        
        public List<Boat> SearchByHin(string HIN)
        {
            List<Boat> result = new List<Boat>();
            foreach (Boat boat in Boats)
            {
                if (boat.HIN.Contains(HIN, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(boat);
                }
            }
            return result;
        }

        public void PrintMenu()
        {
            Console.WriteLine("--- boats ---");
            if (Boats.Count == 0)
            {
                Console.WriteLine("(no boats)");
            }
            foreach (Boat boat in Boats)
            {
                Console.WriteLine(boat);
            }
            Console.WriteLine();
        }

        private Boat? FindExact(int id)
        {
            foreach (Boat boat in Boats)
            {
                if (boat.Id ==id)
                {
                    return boat;
                }
            }
            return null;
        }

        public override string ToString()
        {
            return $"boats with {Boats.Count} boats";
        }
    }
}