using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class MemberService
    {
        private readonly IBaseRepository<Member> _memberRepo = new MemberRepository();

        public List<Member> GetAllMembers() => _memberRepo.GetAll();
        public Member GetMemberById(int id) => _memberRepo.GetById(id);

        public void AddMember(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FullName) || string.IsNullOrWhiteSpace(member.Email))
                throw new Exception("Ad və Email mütləqdir.");
            _memberRepo.Add(member);
        }

        public void UpdateMember(Member member) => _memberRepo.Update(member);
        public void DeleteMember(int id) => _memberRepo.Delete(id);
    }
}