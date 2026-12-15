using Core_lib.Models;
using Core_lib.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    internal interface IMembersRepo
    {
        abstract Member Add(Member member);
        abstract Member GetById(int id);
        abstract List<Member> GetAll();
        void RemoveById(int id);
        abstract Member Remove(Member member);
        void Update(int id, Member member);
    }
}
