using GymApp.Core.DTO.MemberDTO;


namespace GymApp.Application.Interface
{
    public interface IMemberManege
    {
        Task<List<MemberReqDto>> GetAllMember();
        Task<MembersDto> GetMemberById(int id);
        Task<MembersDto?> AddMembers(MemberReqDto membersDto);
        Task<MembersDto> Modify(MembersDto membersDto, int id);
        Task<string> Delete(int id);
        Task<List<MembersDto>> GetMemberAllDetails();
    }
}
