using GymApp.Core.DTO.AuthDTO;
using GymApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Application.Interface
{
    public interface IAuthenticationServices
    {

        Task<RegisterModel> regiseter(RegisterDto registerDto);
        Task<string> login(LoginDto loginDto);
        Task<bool> BlockMemberAsync(int memberId, bool blockStatus);
    }
}
