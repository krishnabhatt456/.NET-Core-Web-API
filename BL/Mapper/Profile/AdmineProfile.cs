using DAL.Models;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Mapper.Profile
{
    public class AdminProfile : AutoMapper.Profile

    {
        public  AdminProfile()
        {
            CreateMap<Bank, BankDTO>().ReverseMap();
            CreateMap<Bank, BankDTO>().ReverseMap();
            CreateMap<User , UserDTO>().ReverseMap();
        }
    }


}
