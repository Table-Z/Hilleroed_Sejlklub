using Core_lib.ErrorHandler.ClubActivityException;
using Core_lib.Interfaces;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Repo
{
    public class ClubActivitiesRepo : IClubActivitiesRepo
    {
        private int _nextId = 1;
        public List<ClubActivity> _clubActivities = new();

        public ClubActivity Add(ClubActivity clubActivity)
        {
            if (clubActivity==null)
            {
                throw new Exception();
            }
            _clubActivities.Add(clubActivity);
            clubActivity.Id = _nextId++;
            return clubActivity;

        }

        public ClubActivity GetById(int id)
        {
            foreach (ClubActivity clubActivity in _clubActivities)
            {
                if (clubActivity.Id == id)
                {
                    return clubActivity;
                }
            }

            throw new ClubActivityNotFoundException("Club could not be found");
        }

        public List<ClubActivity> GetAll()
        {
            foreach (ClubActivity clubActivity in _clubActivities)
            {
                return _clubActivities;
            }

            throw new Exception();
        }

        public void RemoveById(int id)
        {
            for (int i = 0; i < _clubActivities.Count; i++)
            {
                if (_clubActivities[i].Id == id)
                {
                    _clubActivities.RemoveAt(i);
                    return;
                }
            }

            throw new Exception();
        }

        public ClubActivity Remove(ClubActivity clubActivity)
        {
            if (clubActivity==null)
            {
                throw new Exception();
            }
            else if (!_clubActivities.Remove(clubActivity))
            {
                throw new Exception();
            }
            return clubActivity;
        }

        public void Update(int id, ClubActivity clubActivity)
        {
            for (int i = 0; i < _clubActivities.Count; i++)
            {
                if (_clubActivities[i].Id == id)
                {
                    _clubActivities[i] = clubActivity;
                    return;
                }
            }

            throw new ClubActivityNotFoundException("Club activity could not be found and therfore not be updateed, pease check if you have given valid input");
        }

    }
}
