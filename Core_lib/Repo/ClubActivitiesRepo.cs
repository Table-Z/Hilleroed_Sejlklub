using Core_lib.ErrorHandler.ClubActivityException;
using Core_lib.Interfaces;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Repo
{
    internal class ClubActivitiesRepo : IClubActivitiesRepo
    {
        public static List<ClubActivity> clubActivitiesRepo = new List<ClubActivity>();

        public static void AddClubActivity(ClubActivity clubActivity)
        {
            if (clubActivity==null)
            {
                throw new Exception();
            }
            clubActivitiesRepo.Add(clubActivity);
        }

        public static ClubActivity GetById(int id)
        {
            foreach (ClubActivity clubActivity in clubActivitiesRepo)
            {
                if (clubActivity.Id == id)
                {
                    return clubActivity;
                }
            }

            throw new ClubActivityNotFoundException("Club could not be found");
        }

        public static List<ClubActivity> GetAll()
        {
            foreach (ClubActivity clubActivity in clubActivitiesRepo)
            {
                return clubActivitiesRepo;
            }

            throw new Exception();
        }

        public static void RemoveById(int id)
        {
            foreach (ClubActivity clubActivity in clubActivitiesRepo)
            {
                if (clubActivity.Id == id)
                {
                    clubActivitiesRepo.Remove(clubActivity);
                }
            }
        }

        public static void Remove(ClubActivity clubActivity)
        {
            if (clubActivity==null)
            {
                throw new Exception();
            }
            else if (!clubActivitiesRepo.Remove(clubActivity))
            {
                throw new Exception();
            }
           
        }

        public static bool Update(int id, ClubActivity clubActivity)
        {
            foreach (ClubActivity item in clubActivitiesRepo)
            {
                if (clubActivity.Id == id)
                {
                    Update(id, clubActivity);
                }
            }

            throw new ClubActivityNotFoundException("Club activity could not be found and therfore not be updateed, pease check if you have given valid input");
        }

    }
}
