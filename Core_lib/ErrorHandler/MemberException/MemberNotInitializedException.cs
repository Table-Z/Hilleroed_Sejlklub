using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.MemberException
{
    public class MemberNotInitializedException : MemberException
    {
        public MemberNotInitializedException(string message) : base(message) { }
    }
}
