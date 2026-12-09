using Core_lib.ErrorHandler.MemberException;
using Core_lib.Interfaces;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Core_lib.Repo
{
    internal class MembersRepo : IMembersRepo
    {
        public static List<Member> membersRepo = new List<Member>();

        public static void AddMember(Member member) 
        {
            if (member==null)
            {
                throw new MemberNotInitializedException("");
            }
            membersRepo.Add(member);
        }

        public static Member GetById(int id) 
        {
            foreach (Member member in membersRepo)
            {                                
                if(member.Id == id)
                {
                    return member;
                }
            }

            throw new MemberNotFoundException("Member could not found");
        }

        public static List<Member> GetAll() 
        {
            foreach (Member member in membersRepo)
            {
                return membersRepo;
            }

            throw new MembersNotFoundException("");
        }

        public static void RemoveById(int id) 
        {
            foreach (Member member in membersRepo)
            {               
                if (member.Id == id)
                {
                    membersRepo.Remove(member);
                }
            }

            throw new MemberNotFoundException("");
        }

        public static void Remove(Member member) 
        {
            if (membersRepo==null)
            {
                throw new MemberNotInitializedException("");
            }
            else if (!membersRepo.Remove(member))
            {
                throw new MemberNotFoundException("Member could not be found");
            }
        }

        public static bool Update(int id, Member member) 
        {
            foreach (Member item in membersRepo)
            {
                if (member.Id == id)
                {
                    Update(id, member);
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
