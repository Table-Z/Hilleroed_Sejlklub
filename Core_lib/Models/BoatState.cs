using Core_lib.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
namespace Core_lib.Models
{
    public partial class BoatState
    {
        private static int nextid = 0;

        public int Id {get; set;}

        public string? Info
        {
            get;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new BoatException("info må ikke være 0 eller tom");
                field = value;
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

        public override string? ToString()
        {
            return $" alt om bådens status {Id}  {Info}  {state} ";
        }

    }
}
