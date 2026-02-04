using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.BL.Interface
{
    public interface IUserService
    {
        Task<UserDTO> Login(UserDTO userDTO);
    }
}
