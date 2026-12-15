using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.ClubActivityException
{
    public class ClubActivityNotInitializedException : ClubActivityException
    {
        public ClubActivityNotInitializedException(string message = "No one has concived of this activity you are lokking for") : base(message) { }
    }
}
