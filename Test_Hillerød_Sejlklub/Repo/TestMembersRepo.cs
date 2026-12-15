using Core_lib.ErrorHandler.MemberException;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Core_lib.Repo;
using System.ComponentModel.DataAnnotations;

namespace Test_Hillerød_Sejlklub.Repo
{
    [TestClass]
    public class TestMembersRepo
    {
        private MembersRepo membersRepo;
        
        [TestInitialize]
        public void BeforeTest()
        {
            membersRepo = new();

            Member member1 = new Member("A", "a@email.com", "(+45) xx xx xx xx");
            Member member2 = new Member("B", "b@email.com", "(+45) yy yy yy yy");
            Member member3 = new Member("C", "c@email.com", "(+45) zz zz zz zz");

            membersRepo.Add(member1);
            membersRepo.Add(member2);
            membersRepo.Add(member3);

        }

        // Add
        [TestMethod]
        public void Add_MemberExist_AddMember()
        {
            // Arrange
            Member member = new Member("D", "d@email.com", "(+45) ww ww ww ww");
            // Act
            membersRepo.Add(member);   
            // Assert
            Assert.HasCount(4, membersRepo.GetAll());
        }
                
        // GetById
        [TestMethod]
        public void GetById_IdExist_GetMemberById()
        {
            // Arrange

            // Act
            var Member = membersRepo.GetById(1);
            // Assert
            Assert.IsNotNull(Member);
        }

        // GetByName
        //[TestMethod]
        //public void GetByName_MemberExist_GetMemberByName()
        //{
            // Arrange

            // Act

            // Assert
        //}

        // GetAll
        [TestMethod]
        public void GetAll_IdExist_GetAllMembers()
        {
            // Arrange

            // Act
            var List = membersRepo.GetAll();
            // Assert
            Assert.IsNotEmpty(List);
            Assert.HasCount(3, List);
        }

        // RemoveById
        [TestMethod]
        public void RemoveById_IdExist_RemoveMemberById()
        {
            // Arrange

            // Act
            membersRepo.RemoveById(2);
            // Assert
            Assert.HasCount(2, membersRepo.GetAll());
        }

        // Remove
        [TestMethod]
        public void Remove_MemberExist_RemoveMember()
        {
            // Arrange
            var member = membersRepo.GetById(2);
            // Act
            membersRepo.Remove(member);
            // Assert
            Assert.HasCount(2, membersRepo.GetAll());
        }

        // Upadate
        [TestMethod]
        public void Update_memberIdExist_UpdateMember()
        {
            // Arrange
            Member member5 = new Member("", "", "");
            // Act
            membersRepo.Update(1, member5);
            var temp = membersRepo.GetAll();
            // Assert
            Assert.AreSame(member5, membersRepo.GetById(member5.Id));
            Assert.AreSame(member5, temp[0]);
        }


    }
}
