using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    internal interface IClubActivitiesRepo
    {
        void Add(ClubActivity clubActivity) { }
        void GetById(int id) { }
        void GetAll() { }
        void RemoveById(int id) { }
        void Remove(ClubActivity clubActivity) { }
        void Update(int id, ClubActivity clubActivity) { }
    }
}
