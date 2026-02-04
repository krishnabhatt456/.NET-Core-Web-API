using AutoMapper;
using BL.BL.Interface;
using COMMAN_UTILITY.Logger;
using DAL.UOW;
using DTO;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.BL.Service
{
    public class UserService : IUserService
    {
        private readonly Unitofwork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IMessageLogger _messageLogger;



        /// <summary>
        /// Constructor
        /// </summary>
        public UserService(IMapper mapper, IConfiguration configuration, IMessageLogger logger)
        {
            _messageLogger = logger;
            _unitOfWork = new Unitofwork(configuration, logger);
            _configuration = configuration;
            _mapper = mapper;

        }
       public async  Task<UserDTO> Login(UserDTO userDTO)
        {
            try
            {
                var user = _unitOfWork.UserRepo.GetAll(u => u.UserName == userDTO.UserName
                && u.PassWord == userDTO.PassWord).FirstOrDefault();
                var user2 = _unitOfWork.UserRepo.GetAll();

                if (user == null) { }

                var mappedDTO = _mapper.Map<UserDTO>(user);
                return mappedDTO;


            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
