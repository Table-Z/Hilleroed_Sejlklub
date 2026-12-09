using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.MemberException
{
    public class MembersNotFoundException : Exception
    {
        public MembersNotFoundException(string message) : base(message) { }
    }
}
