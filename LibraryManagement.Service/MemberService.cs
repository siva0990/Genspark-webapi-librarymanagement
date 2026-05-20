using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryManagement.Models;
using LibraryManagement.Repository;

namespace LibraryManagement.Service
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<Member> AddMemberAsync(Member member)
        {
            ValidateMember(member);
            
            if (member.MembershipDate == default)
            {
                member.MembershipDate = DateTime.UtcNow;
            }
            else
            {
                member.MembershipDate = DateTime.SpecifyKind(member.MembershipDate, DateTimeKind.Utc);
            }

            return await _memberRepository.AddMemberAsync(member);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _memberRepository.GetAllMembersAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _memberRepository.GetMemberByIdAsync(id);
        }

        public async Task<IEnumerable<Member>> SearchMembersAsync(string searchText)
        {
            return await _memberRepository.SearchMembersAsync(searchText);
        }

        private void ValidateMember(Member member)
        {
            if (!IsValidMember(member))
            {
                throw new MemberValidationException(GetMemberValidationError(member));
            }
        }

        private bool IsValidMember(Member member)
        {
            return !string.IsNullOrWhiteSpace(member.FullName) &&
                   !string.IsNullOrWhiteSpace(member.Email) &&
                   !string.IsNullOrWhiteSpace(member.PhoneNumber);
        }

        private string GetMemberValidationError(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.FullName))
                return "Member full name should not be empty.";
            
            if (string.IsNullOrWhiteSpace(member.Email))
                return "Email should not be empty.";
            
            if (string.IsNullOrWhiteSpace(member.PhoneNumber))
                return "Phone number should not be empty.";

            return "Member validation failed.";
        }
    }
}
