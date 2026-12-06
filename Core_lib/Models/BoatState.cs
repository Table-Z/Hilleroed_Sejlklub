using System;
using System.Collections.Generic;
using System.Text;
using Core_lib.ErrorHandler;
namespace Core_lib.Models
{
    public partial class BoatState
    {
        private int nextid = 0;

        public int Id {get; set;}

        public string? Info
        {
            get => Info;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new BoatException("info må ikke være 0 eller tom");
            }
        }

        public State state {get; set;}

        public BoatState (int id,string info,State state)
        {
            nextid = nextid++;
            Id = id;
            Info= info;
            this.state = state;
        
        }
    }
}
