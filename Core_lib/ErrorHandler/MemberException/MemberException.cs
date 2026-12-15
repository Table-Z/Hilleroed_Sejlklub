using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.MemberException
{
    public class MemberException : Exception
    {
        protected MemberException(string message) : base(message) { }
    }
       
}
