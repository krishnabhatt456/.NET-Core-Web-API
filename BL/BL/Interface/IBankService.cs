using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.BL.Interface
{
    public interface IBankService
    {
        Task<BankDTO> AddBank(BankDTO bankDTO);
        Task<BankDTO> Delete (BankDTO bankDTO);
        Task<BankDTO> getbyid(BankDTO bankDTO);
        Task<BankDTO> Update (BankDTO bankDTO);
        Task<IList<BankDTO>> GetAll (BankDTO bankDTO);

        Task<BankDTO> AddBanksp(BankDTO bankDTO);
        Task<BankDTO> Deletesp(BankDTO bankDTO);
        Task<BankDTO> getbyidsp(BankDTO bankDTO);
        Task<BankDTO> Updatesp(BankDTO bankDTO);
        Task<IList<BankDTO>> GetAllsp();

    }

   
}
