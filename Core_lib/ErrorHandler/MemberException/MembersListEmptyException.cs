using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.ErrorHandler.MemberException
{
    internal class MembersListEmptyException(string message = "Sorry List is empty") : MemberException(message) { }
    
}
