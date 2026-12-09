using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.ClubActivityException
{
    public class ClubActivityNotFoundException : Exception
    {
        public ClubActivityNotFoundException(string message) : base(message) { }
        
    }
}
