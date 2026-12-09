using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    internal interface IMembersRepo
    {
        void Add(Member member) { }
        void GetById(int id) { }
        void GetAll() { }
        void RemoveById(int id) { }
        void Remove(Member member) { }
        void Update(int id, Member member) { }
    }
}
