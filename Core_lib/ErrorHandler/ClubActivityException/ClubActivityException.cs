using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.ClubActivityException
{
    public class ClubActivityException : Exception
    {
        protected ClubActivityException(string message) : base(message) { }
    }
}
