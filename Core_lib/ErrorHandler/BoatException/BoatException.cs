using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler
{
    public class BoatException : Exception
    {
        public BoatException(string message) : base(message) { }
    }
}
