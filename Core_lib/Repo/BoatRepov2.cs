using Core_lib.Interfaces;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

using System.Xml.Linq;

namespace Core_lib.Repo
{
    //vi laver vores båd rep også laver vi alle metoderen til at sætte vores både ind i vores Dictionary, samt til at slette dem og søge efter dem.
    public class BoatRepov2: IBoatRepov2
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
        public bool Update(int id, string name, string description, double maxClearance)
        {
            if (!boatz.TryGetValue(id, out Boat? boat))
                return false;

            if (boat.BoatType is null || boat.BoatState is null)
                return false;

            boat.BoatType.Name = name;
            boat.BoatType.MaxCleareance = maxClearance;
            boat.BoatState.Info = description;
            return true;
        }

        // Delete sletter båd som vi giver id på
        public bool Delete(int id)
        {
            return boatz.Remove(id);
        }


        public bool Deletev2(string HIN)
        {
            foreach (var kvp in boatz)
            {
                if (kvp.Value.HIN == HIN)
                {
                    return boatz.Remove(kvp.Key);
                }
            }
            return false;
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
        //vi printer en menu som printer alt vores data ud vi har på bådene.
        public void Printbåde()
        {
            Console.WriteLine("--- både ---");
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



        // SearchByState søger efter både efter hvad deres state er, så som om de i brug eller ej. den laver en liste af de både som har den state som vi sætter ind i metoden.
        public List<Boat> SearchByState(State state)
        {
            List<Boat> result = new List<Boat>();
            foreach (Boat boat in boatz.Values)
            {
                if (boat.BoatState.state == state)
                {
                    result.Add(boat);
                }
            }
            return result;
        }
        //vi udskriver en string som fortæller hvor mange både vi har i vores klub.
        public override string ToString()
        {
            return $"vi har {boatz.Count} både i vores klub ";
        }

         
    }
}
