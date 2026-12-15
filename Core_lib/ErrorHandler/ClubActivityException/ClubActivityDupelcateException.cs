using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.ClubActivityException
{
    public class ClubActivityDupelcateException : ClubActivityException
    {
        public ClubActivityDupelcateException(string message = "This action is redundant, what you want all ready exists") : base(message) { }
    }
}
