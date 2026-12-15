using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Interfaces
{
    internal interface IClubActivitiesRepo
    {
        abstract ClubActivity Add(ClubActivity clubActivity);
        abstract ClubActivity GetById(int id);
        abstract List<ClubActivity> GetAll();
        void RemoveById(int id);
        abstract ClubActivity Remove(ClubActivity clubActivity);
        void Update(int id, ClubActivity clubActivity);
    }
}
