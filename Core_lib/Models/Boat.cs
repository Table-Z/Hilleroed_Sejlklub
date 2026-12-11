using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Core_lib.ErrorHandler;
namespace Core_lib.Models
{
    public partial class Boat
    {
        private static int nextid = 0;
        public int Id { get; set; }

        public BoatType? BoatType {get; set;}

        public string HIN
        {
            get;
        
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new BoatException("HIN må ikke være 0 eller tom");

           
                if (value.Length != 14)

                    throw new BoatException("HIN skal være 14 tegn langt");

                // HIN = value;
                field = value;
            }

        }
        public string Sailnumber
        {
            get;
            set
            {

                if (value is null|| value.Length!=7)

                    throw new BoatException("sailnumber må ikke være tomt/nul samt skal være 7 tegn langt hvor det er 3 bukstaver også 4 tal");

                value = value.ToUpper();

                if (string.IsNullOrWhiteSpace(value) ||
                    !Regex.IsMatch(value, @"^[A-Z]{3}[0-9]{4}$"))
                    throw new BoatException("Sailnumber skal være 3 bukstaver og derefter 4 tal");

                //Sailnumber = value;
                field = value;
            }
        }

        public BoatState BoatState {get; set;}

        public Boat(int id,BoatType boattype,string sailnumber,string Hin,BoatState boatState)
        {
            if (boattype is null)
            throw new BoatException("BoatType må ikke være 0 eller tom");

            if (boatState is null)
                throw new BoatException("BoatState må ikke være 0 eller tom");

            nextid++;
            BoatType = boattype;
            Sailnumber = sailnumber;
            Id = id;
            HIN = Hin;
            BoatState = boatState;
        }



        public override string? ToString()
        {
            return $"de vigtiste info id {Id} HIN {HIN} sailnumber {Sailnumber}  boattype {BoatType} boatstate {BoatState} ";
        }

    }
}