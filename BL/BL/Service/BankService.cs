using AutoMapper;
using BL.BL.Interface;
using BL.Mapper.Profile;
using COMMAN_UTILITY.Logger;
using DAL.Models;
using DAL.UOW;
using DTO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Text;

namespace BL.BL.Service
{
    public class BankService : IBankService
    {
        private readonly Unitofwork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IMessageLogger _messageLogger;



        /// <summary>
        /// Constructor
        /// </summary>
        public BankService(IMapper mapper, IConfiguration configuration, IMessageLogger logger)
        {
            _messageLogger = logger;
            _unitOfWork = new Unitofwork(configuration, logger);
            _configuration = configuration;
            _mapper = mapper;

        }

        #region 'Entityframework'

        public async Task<BankDTO> AddBank(BankDTO bankDTO)
        {
            try
            {
                var mappedmodel = _mapper.Map<Bank>(bankDTO);
                var addedBank = _unitOfWork.Bankrepo.Add(mappedmodel);
                await _unitOfWork.SaveAsync();

                var mappedDTO = _mapper.Map<BankDTO>(addedBank);
                return mappedDTO;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<BankDTO> Delete(BankDTO bankDTO)
        {
            try
            {
                var mappedmodel = _mapper.Map<Bank>(bankDTO);
                var DeleteBank = _unitOfWork.Bankrepo.Delete(mappedmodel);
                await _unitOfWork.SaveAsync();

                var mappedDTO = _mapper.Map<BankDTO>(DeleteBank);
                return mappedDTO;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<BankDTO> getbyid(BankDTO bankDTO)
        {
            try
            {
                var mappedmodel = _mapper.Map<Bank>(bankDTO);
                var Bankdetails = _unitOfWork.Bankrepo.GetById(mappedmodel.BankId);


                var mappedDTO = _mapper.Map<BankDTO>(Bankdetails);
                return mappedDTO;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task<BankDTO> Update(BankDTO BankDTO)
        {
            try
            {
                var existingrecord = _unitOfWork.Bankrepo.GetById(BankDTO.BankId);


                existingrecord.BankName = BankDTO.BankName;
                existingrecord.BranchName = BankDTO.BranchName;
                existingrecord.Ifsccode = BankDTO.Ifsccode;
                existingrecord.Address = BankDTO.Address;
                existingrecord.City = BankDTO.City;
                existingrecord.State = BankDTO.State;
                existingrecord.ContactNumber = BankDTO.ContactNumber;
                existingrecord.EstablishedYear = BankDTO.EstablishedYear;


                var updatedrecord = _unitOfWork.Bankrepo.Update(existingrecord);
                await _unitOfWork.SaveAsync();

                var mappedDTO = _mapper.Map<BankDTO>(updatedrecord);
                return mappedDTO;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IList<BankDTO>> GetAll(BankDTO bankDTO)
        {
            try
            {

                var GetAllBank = _unitOfWork.Bankrepo.GetAll();

                var mappedDTO = _mapper.Map<IList<BankDTO>>(GetAllBank);
                return mappedDTO;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        #endregion



        #region 'Storeprocedure'

    public async    Task<BankDTO> AddBanksp(BankDTO bankDTO)
        {
            try
            {              
                var addedBank = await _unitOfWork.Bankrepo.AddBank(bankDTO);
            
               if (addedBank == null)
                {
                    return null;
                }
                return addedBank;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<BankDTO> Deletesp (BankDTO bankDTO)
        {
            try
            {
                var deleteBank = await _unitOfWork.Bankrepo.DeleteBank(bankDTO);

                if (deleteBank == null)
                { 
                    return null;
                }
                return deleteBank;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

    public    async Task<BankDTO> getbyidsp(BankDTO bankDTO)
        {
            try
            {
                var getidBank = await _unitOfWork.Bankrepo.Getbyidsp(bankDTO);

                if (getidBank == null)
                {
                    return null;
                }
                return getidBank;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async  Task<BankDTO> Updatesp(BankDTO bankDTO)
        {
            try
            {
                var updateBank = await _unitOfWork.Bankrepo.UpdateBank(bankDTO);

                if (updateBank == null)
                {
                    return null;
                }
                return updateBank;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

       public async Task<IList<BankDTO>>GetAllsp()
        {
            try
            {
                var getallBank = await _unitOfWork.Bankrepo.GetAllBank();

                if (getallBank == null)
                {
                    return null;
                }
                return getallBank;

            }
            catch (Exception ex)
            {
                return null;
            }
        }


        #endregion

    }
}
