using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Repo
{
    internal class ClubActivityRepo
    {
        public static List<ClubActivity> clubActivityRepo = new List<ClubActivity>();

        public static void AddEvent(int id, string description, string title)
        {
            clubActivityRepo.Add(new ClubActivity(id, description, title));
        }

        public static ClubActivity GetById(int id)
        {
            foreach (ClubActivity clubActivity in clubActivityRepo)
            {
                if (clubActivity.Id == id)
                {
                    return clubActivity;
                }
            }

            throw new Exception();
        }

        public static List<ClubActivity> GetAll()
        {
            foreach (ClubActivity clubActivity in clubActivityRepo)
            {
                return clubActivityRepo;
            }

            throw new Exception();
        }

        public static void RemoveById(int id)
        {
            foreach (ClubActivity clubActivity in clubActivityRepo)
            {
                if (clubActivity.Id == id)
                {
                    clubActivityRepo.Remove(clubActivity);
                }
            }
        }

        public static void Remove(ClubActivity clubActivity)
        {
            foreach (ClubActivity item in clubActivityRepo)
            {
                if (clubActivity == clubActivity)
                {
                    clubActivityRepo.Remove(clubActivity);
                }
            }
        }

        public static bool Update(int id, ClubActivity clubActivity)
        {
            foreach (ClubActivity item in clubActivityRepo)
            {
                if (clubActivity.Id == id)
                {
                    Update(id, clubActivity);
                }
            }

            throw new Exception();
        }

    }
}
