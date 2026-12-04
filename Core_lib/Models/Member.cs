using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Core_lib.Models
{
    internal class Member
    {
        private int NextId = 0;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public Member(int id, string name, string email, string phone)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
        }

        public override string? ToString()
        {
            return $"{Id}{Name}\n{Email}\n{Phone}";
        }
        
    }
}
