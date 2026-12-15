using Core_lib.ErrorHandler.MemberException;
using Core_lib.Interfaces;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core_lib.Repo
{
    public class MembersRepo : IMembersRepo
    {
        private int _nextId = 1;
        public List<Member> _members = new();

        public Member Add(Member member) 
        {
            if (member==null)
            {
                throw new MemberNotInitializedException();
            }
            _members.Add(member);
            member.Id = _nextId++;
            return member;
        }

        public List<Member> GetAll()
        {
            foreach (Member member in _members)
            {
                return _members;
            }

            throw new MemberDuplicateException();
        }

        public Member GetById(int id) 
        {
            foreach (Member member in _members)
            {                                
                if (member.Id == id)
                {
                    return member;
                }
            }

            throw new MemberNotFoundException(id);
        }

        public Member GetByName(string name)
        {
            foreach (Member member in _members)
            {
                if (member.Name == name)
                {
                    return member;
                }
            }

            throw new MemberNotFoundException("Member could not be found");
        }

        public Member Remove(Member member) 
        {
            if (_members==null)
            {
                throw new MemberNotInitializedException();
            }
            else if (!_members.Remove(member))
            {
                throw new MemberNotFoundException("Member could not be found");
            }
            return member;
        }

        public void RemoveById(int id)
        {
            for (int i = 0; i < _members.Count; i++)
            {
                if (_members[i].Id == id)
                {
                    _members.RemoveAt(i);
                    return;
                }
            }

            throw new MemberNotFoundException(id);
        }

        public void Update(int id, Member member) 
        {
            for (int i = 0; i < _members.Count; i++)
            {
                if (_members[i].Id == id)
                {
                    _members[i] = member;
                    return;
                }
            }            

            throw new MemberNotFoundException(id);
        }

    }
}
