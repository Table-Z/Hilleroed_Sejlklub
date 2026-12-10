using Core_lib.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Models
{
    public class BoatType
    {
        public int Id { get; set; }

        public string? Name 
        {
            get;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new BoatException("name må ikke være 0 eller tom");

                if (value.Length > 40)

                    throw new BoatException("Navnet nå højst være 40 tegn langt");

                //Name = value;
                field = value;
            }

        }

        public double MaxCleareance { get; set; }

        public double Draft { get; set; }

        public double Length { get; set; }

        public double Wide { get; set; }

        public double DryWheight { get; set;}

        public string ?Model { get; set; }

        public int BuildYear { get; set; }

        public string ?EngineDetails { get; set; }


        #region con
        public BoatType(int id, string name, double max, double draft,double length, double wide, double dryweight, string model, int buildyear, string engine)
        {
            Id = id;
            Name = name;
            MaxCleareance = max;
            Draft = draft;
            Length = length;
            Wide = wide;
            DryWheight = dryweight;
            Model = model;
            BuildYear = buildyear;
            EngineDetails = engine;
        }

        public override string? ToString()
        {
            return $" alt om båd typen id {Id} Name {Name}  MaxCleareance {MaxCleareance} Draft {Draft} Length {Length} Wide {Wide} DryWheight {DryWheight} Model {Model} BuildYear {BuildYear} EngineDetails {EngineDetails}";
        }

    }

}
    #endregion