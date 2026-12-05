using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Core_lib.Repo
{
    //vi laver vores båd rep også laver vi alle metoderen til at sætte vores både ind i vores Dictionary, samt til at slette dem og søge efter dem.
    public class Bådrepov2
    {
        private readonly Dictionary<int, Boat> boatz = new Dictionary<int, Boat>();

        // Create: returns false if the pizza number is already in use
        public bool Create(Boat boat)
        {
            return boatz.TryAdd(boat.Id, boat);
        }

        // vi finder en båd ved at læse det id vi sætter ind
        public Boat? Read(int Boatid)
        {
            boatz.TryGetValue(Boatid, out Boat? boat);
            return boat;
        }

        // Update: replaces name, description and price on an existing pizza
        public bool Update(int id, string name, string description, double maxCleareance)
        {
            if (boatz.TryGetValue(id, out Boat? boat))
            {
                return false;
            }
            boat?.BoatType?.Name = name;
            boat?.BoatState?.Info = description;
            boat?.BoatType?.MaxCleareance = maxCleareance;
            return true;
        }

        // Delete sletter båd som vi giver id på
        public bool Delete(int id)
        {
            return boatz.Remove(id);
        }

        // SearchBoats søger efter en båd efter dens id, hvis den ikke findes returnere den null.
        public Boat? SearchBoats(int id)
        {
            boatz.TryGetValue(id, out Boat? boat);
            return boat;
        }

        // Searchboat søger eftere en båd efter hvad dens navn er.
        public Boat? Searchboat(string name)
        {
            foreach (Boat boat in boatz.Values)
            {
                if (boat.BoatType?.Name?.Contains(name, StringComparison.OrdinalIgnoreCase) == true)
                {
                    return boat;
                }
            }
            return null;
        }
        //vi printer en menu som printer alt vores data ud vi har på bådene som en menu.
        public void Printbåde()
        {
            Console.WriteLine("--- både - menu ---");
            if (boatz.Count == 0)
            {
                Console.WriteLine("( vi har ingen både)");
            }
            foreach (KeyValuePair<int, Boat> entry in boatz.OrderBy(b => b.Key))
            {
                Console.WriteLine(entry.Value);
            }
            Console.WriteLine();
        }
        //vi udskriver en string som fortæller hvor mange både vi har i vores klub.
        public override string ToString()
        {
            return $"vi har {boatz.Count} både i vores klub ";
        }
    }
}
