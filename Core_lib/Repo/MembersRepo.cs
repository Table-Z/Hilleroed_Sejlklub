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

        public static void AddMember(int id, string name, string email, string phone) 
        {
            membersRepo.Add(new Member(id, name, email, phone));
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

            throw new Exception();
        }

        public static List<Member> GetAll() 
        {
            foreach (Member member in membersRepo)
            {
                return membersRepo;
            }

            throw new Exception();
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
        }

        public static void Remove(Member member) 
        {
            foreach (Member item in membersRepo)
            {
                if (member==member)
                {
                    membersRepo.Remove(member);
                }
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

            throw new Exception();
        }

    }
}
