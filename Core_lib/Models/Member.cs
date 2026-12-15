using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Core_lib.Models
{
    public class Member 
    {        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public Member(string name, string email, string phone)
        {            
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
