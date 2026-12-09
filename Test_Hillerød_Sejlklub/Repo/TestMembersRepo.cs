using Core_lib.ErrorHandler.MemberException;
using Test_Hillerød_Sejlklub.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test_Hillerød_Sejlklub.Repo
{
    internal class TestMembersRepo
    {
        public static List<TestMember> testMembersRepo = new List<TestMember>();

        public static void AddTestMember(TestMember testMember)
        {
            if (testMember == null)
            {
                throw new MemberNotInitializedException("");
            }
            testMembersRepo.Add(testMember);
        }

        public static TestMember GetByTestId(int testId)
        {
            foreach (TestMember testMember in testMembersRepo)
            {
                if (testMember.TestId == testId)
                {
                    return testMember;
                }
            }

            throw new MemberNotFoundException("Member could not found");
        }

        public static List<TestMember> GetAllTest()
        {
            foreach (TestMember testMember in testMembersRepo)
            {
                return testMembersRepo;
            }

            throw new MembersNotFoundException("");
        }

        public static void RemoveByTestId(int testId)
        {
            foreach (TestMember testMember in testMembersRepo)
            {
                if (testMember.TestId == testId)
                {
                    testMembersRepo.Remove(testMember);
                }
            }

            throw new MemberNotFoundException("");
        }

        public static void RemoveTest(TestMember testMember)
        {
            if (testMembersRepo == null)
            {
                throw new MemberNotInitializedException("");
            }
            else if (!testMembersRepo.Remove(testMember))
            {
                throw new MemberNotFoundException("Member could not be found");
            }
        }

        public static bool UpdateTest(int testId, TestMember testMember)
        {
            foreach (TestMember item in testMembersRepo)
            {
                if (testMember.TestId == testId)
                {
                    UpdateTest(testId, testMember);
                }
            }

            throw new MemberNotFoundException("Member could not be found and therfore not be updateed, pease check if you have given valid input");
        }

        //public static List<Member> SearchById(int id) 
        //{
        //    List<Member> result = new List<Member>();
        //    foreach (Member member in membersRepo)
        //    {
        //        if (member.Id.CompareTo(id.ToString(member))
        //        {
        //            result.Add(member);
        //        }
        //    }

        //    return result;
        //}
    }
}
