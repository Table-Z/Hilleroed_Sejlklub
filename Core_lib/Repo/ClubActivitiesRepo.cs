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
            if (clubActivity == null)
            {
                throw new ClubActivityNotInitializedException();
            }
            if (_clubActivities.Contains(clubActivity))
            {
                throw new ClubActivityDupelcateException();
            }
            _clubActivities.Add(clubActivity);
            clubActivity.Id = _nextId++;
            return clubActivity;

        }        

        public List<ClubActivity> GetAll()
        {
            foreach (ClubActivity clubActivity in _clubActivities)
            {
                return _clubActivities;
            }

            throw new ClubAcitvitiesListEmptyException();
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

            throw new ClubActivityNotFoundException(id);
        }     
        
        public ClubActivity GetByTitle(string title)
        {
            foreach (ClubActivity clubActivity in _clubActivities)
            {
                if (clubActivity.Title == title)
                {
                    return clubActivity;
                }
            }

            throw new ClubActivityNotFoundException("The activity you are looking for could not be found");
        }

        public ClubActivity Remove(ClubActivity clubActivity)
        {
            if (clubActivity==null)
            {
                throw new ClubActivityNotInitializedException();
            }
            else if (!_clubActivities.Remove(clubActivity))
            {
                throw new ClubActivityNotFoundException($"{clubActivity.Id} was not found and can therfore can not be removed");
            }
            return clubActivity;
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

            throw new ClubActivityNotFoundException(id);
        }

        public void Update(int id, ClubActivity clubActivity)
        {
            if (clubActivity == null)
            {
                throw new ClubActivityNotInitializedException(); 
            }
            for (int i = 0; i < _clubActivities.Count; i++)
            {
                if (_clubActivities[i].Id == id)
                {
                    _clubActivities[i] = clubActivity;
                    return;
                }
            }

            throw new ClubActivityNotFoundException(id);
        }

    }
}
