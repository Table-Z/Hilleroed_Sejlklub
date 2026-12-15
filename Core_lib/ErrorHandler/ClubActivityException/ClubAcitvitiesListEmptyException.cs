using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.ClubActivityException
{
    public class ClubAcitvitiesListEmptyException(string message = "Sorry List is empty") : ClubActivityException(message) { }
}
