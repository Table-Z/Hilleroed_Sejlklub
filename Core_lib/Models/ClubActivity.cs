using Core_lib.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Models
{
    internal class ClubActivity 
    {
        private int NextId = 0;
        public int Id { get; set; }
        public List<Member> membersList = new List<Member>();
        public string Description { get; set; }
        public string Title { get; set; }

        public ClubActivity(int id, string description, string title)
        {
            Id = id;
            Description = description;
            Title = title;
        }

        public override string? ToString()
        {
            return $"{Id}{Title}\n{Description}";
        }


    }
}
