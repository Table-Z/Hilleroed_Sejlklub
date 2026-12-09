using Test_Hillerød_Sejlklub.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test_Hillerød_Sejlklub.Interfaces
{
    internal interface ITestMemberRepo
    {
        void AddTest(TestMember testMember) { }
        void GetByTestId(int testId) { }
        void GetAllTest() { }
        void RemoveByTestId(int testId) { }
        void RemoveTest(TestMember testMember) { }
        void UpdateTest(int testId, TestMember testMember) { }
    }
}
