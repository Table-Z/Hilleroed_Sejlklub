using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.MemberException
{
    public class MemberNotFoundException : MemberException
    {
        public MemberNotFoundException(int id) : base($"Member with {id} was not found") { }        
        public MemberNotFoundException(string message= "Member was not found") : base(message) { }
    }
}
