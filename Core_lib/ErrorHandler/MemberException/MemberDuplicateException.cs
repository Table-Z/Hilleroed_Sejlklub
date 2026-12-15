using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.MemberException
{
    public class MemberDuplicateException : MemberException
    {
        public MemberDuplicateException(string message = "This action is redundant, what you want all ready exists") : base(message) { }
    }
}
