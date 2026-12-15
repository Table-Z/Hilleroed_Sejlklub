using Core_lib.Models;
using Core_lib.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test_Hillerød_Sejlklub.Repo
{
    [TestClass]
    public class TestClubActivitiesRepo
    {
        private ClubActivitiesRepo clubActivitiesRepo;

        [TestInitialize]
        public void BeforeTest()
        {
            clubActivitiesRepo = new();

            ClubActivity clubActivity1 = new ClubActivity("", "");
            ClubActivity clubActivity2 = new ClubActivity("", "");
            ClubActivity clubActivity3 = new ClubActivity("", "");

            clubActivitiesRepo.Add(clubActivity1);
            clubActivitiesRepo.Add(clubActivity2);
            clubActivitiesRepo.Add(clubActivity3);

        }

        // Add
        [TestMethod]
        public void Add_ClubActivityExist_AddClubActivity()
        {
            // Arrange
            ClubActivity clubActivity = new ClubActivity("", "");
            // Act
            clubActivitiesRepo.Add(clubActivity);
            // Assert
            Assert.HasCount(4, clubActivitiesRepo.GetAll());
        }

        // GetById
        [TestMethod]
        public void GetById_IdExist_GetClubActivityById()
        {
            // Arrange

            // Act
            var ClubActivity = clubActivitiesRepo.GetById(1);
            // Assert
            Assert.IsNotNull(ClubActivity);
        }

        // GetByName
        //[TestMethod]
        //public void GetByName_ClubActivityExist_GetClubActivityByName()
        //{
        // Arrange

        // Act

        // Assert
        //}

        // GetAll
        [TestMethod]
        public void GetAll_IdExist_GetAllClubActivities()
        {
            // Arrange

            // Act
            var List = clubActivitiesRepo.GetAll();
            // Assert
            Assert.IsNotEmpty(List);
            Assert.HasCount(3, List);
        }

        // RemoveById
        [TestMethod]
        public void RemoveById_IdExist_RemoveClubActivityById()
        {
            // Arrange

            // Act
            clubActivitiesRepo.RemoveById(2);
            // Assert
            Assert.HasCount(2, clubActivitiesRepo.GetAll());
        }

        // Remove
        [TestMethod]
        public void Remove_ClubActivityExist_RemoveClubActivity()
        {
            // Arrange
            var clubActivity = clubActivitiesRepo.GetById(2);
            // Act
            clubActivitiesRepo.Remove(clubActivity);
            // Assert
            Assert.HasCount(2, clubActivitiesRepo.GetAll());
        }

        // Upadate
        [TestMethod]
        public void Upadte_ClubActivityExist_UpdateClubActivity()
        {
            // Arrange
            ClubActivity clubActivity = new ClubActivity("", "");
            // Act
            clubActivitiesRepo.Update(1, clubActivity);
            var temp = clubActivitiesRepo.GetAll();
            // Assert
            Assert.AreSame(clubActivity, clubActivitiesRepo.GetById(clubActivity.Id));
            Assert.AreSame(clubActivity, temp[0]);
        }


    }
}
