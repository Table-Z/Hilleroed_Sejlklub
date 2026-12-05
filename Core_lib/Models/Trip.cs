using Core_lib.ErrorHandler.Trip_Exception;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Core_lib.Models
{
    public class Trip
    {
        private static int _nextId = 0;

        public Trip(Boat boat, DateOnly day, DateTime startTime, DateTime endTime)
        {
            Id = _nextId;
            Boat = boat;
            Day = day;
            StartTime = startTime;
            EndTime = endTime;
            _nextId++;
        }

        public int Id { get; }

        //public List<Member> Members { get; set; }

        public Boat Boat { get; 
            set 
            { 
                if (value is null) throw new NotImplementedException();
                field = value;
            }}
        
        public DateOnly Day { get; 
            set 
            {
                if (value < DateOnly.FromDateTime(DateTime.Today)) throw new TripDayInThePast();
                field = value;
                    
            }}

        //should we add a check for open time??
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }


        public override string ToString()
        {
            string temp = $"Boat: {Boat.HIN} is going on a trip the {Day} from {StartTime} to {EndTime} with \n";
            //if(Members.Count > 0)
            //{
            //    foreach (var item in Members)
            //    {
            //        temp += $"{item.name}";
            //    }
            //}
            return temp;
        }

    }
}
