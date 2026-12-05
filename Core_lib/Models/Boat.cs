using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Core_lib.Models
{
    public class Boat
    {
        private int nextid = 0;
        public int Id { get; set; }

        public required BoatType? BoatType { get; set; }

        public string HIN { get; set; }

        public required BoatState BoatState { get; set; }

        public Boat(int id,BoatType boattype,string Hin, int buildyear,BoatState boatState)
        {
            nextid = nextid++;
            Id = id;
            HIN = Hin;
            BoatType?.BuildYear = buildyear;
            BoatState = boatState;
        }
    }
}
