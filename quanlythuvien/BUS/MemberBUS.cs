using quanlythuvien.DAO;
using quanlythuvien.Entities;

namespace quanlythuvien.BUS
{
    public class MemberBUS
    {
        private readonly MemberDAO _memberDAO;
        public MemberBUS(MemberDAO memberDAO)
        {
            _memberDAO = memberDAO;
        }

        public async Task<List<Member>> ListAllMembersAsync()
        {
            return await _memberDAO.GetAllAsync();
        }
    }
}