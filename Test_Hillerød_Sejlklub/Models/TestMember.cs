using System;
using System.Collections.Generic;
using System.Text;

namespace Test_Hillerød_Sejlklub.Models
{
    public class TestMember
    {
        private int TestNextId = 0;
        public int TestId { get; set; }
        public string TestName { get; set; }
        public string TestEmail { get; set; }
        public string TestPhone { get; set; }

        public TestMember(int testId, string testName, string testEmail, string testPhone)
        {
            TestId = testId;
            TestName = testName;
            TestEmail = testEmail;
            TestPhone = testPhone;
        }

        public override string? ToString()
        {
            return $"{TestId}{TestName}\n{TestEmail}\n{TestPhone}";
        }
    }
}
