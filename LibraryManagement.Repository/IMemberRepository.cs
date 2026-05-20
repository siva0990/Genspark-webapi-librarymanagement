using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryManagement.Models;

namespace LibraryManagement.Repository
{
    public interface IMemberRepository
    {
        Task<Member> AddMemberAsync(Member member);
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<IEnumerable<Member>> SearchMembersAsync(string searchText);
    }
}
