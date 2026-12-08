using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler
{
    public class MemberNotFoundException : Exception
    {
        public MemberNotFoundException(string message) : base(message) { }                                    
    }
}
