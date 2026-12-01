using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Models
{
    public class BoatType
    {

        public int Id { get; set; }

        public string ?Name { get; set; }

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

    }


}
    #endregion