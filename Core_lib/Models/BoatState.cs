using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Models
{
    public class BoatState
    {
        private int nextid = 0;

        public int Id { get; set; }

        public string ?Info { get; set; }

        public State state { get; set; }



        public BoatState (int id,string info,State state)
        {
            nextid = nextid++;
            Id = id;
            Info= info;
        
        }
    }
}
