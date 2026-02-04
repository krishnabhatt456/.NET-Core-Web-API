using COMMAN_UTILITY.Logger;
using COMMAN_UTILITY.MessageLogger;
using DAL.Models;
using DAL.SQLHelper;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.Repo
{
    public class Bankrepo : GenericRepository<Bank>
    {
        private readonly SqlBuilder sqlBuilder;
        public Bankrepo(BankingContext context, IMessageLogger logger) : base(context, logger)
        {
            this.sqlBuilder = new SqlBuilder();
        }

        public async Task<BankDTO> AddBank(BankDTO bankDTO)
        {
            try
            {


                sqlBuilder.BuildParameter("@BankName", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.BankName??"", true);

                sqlBuilder.BuildParameter("@BranchName", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.BranchName ?? "");

                sqlBuilder.BuildParameter("@IFSCCode", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.Ifsccode ?? "");

                sqlBuilder.BuildParameter("@Address", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.Address??"");

                sqlBuilder.BuildParameter("@City", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.City??"");

                sqlBuilder.BuildParameter("@State", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.State ?? "");

                sqlBuilder.BuildParameter("@ContactNumber", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.ContactNumber ?? "");

                sqlBuilder.BuildParameter("@EstablishedYear", SqlDbType.Int, ParameterDirection.Input, bankDTO.EstablishedYear ??0);

                sqlBuilder.BuildParameter("@Image", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.Image ?? "");

                string sqlStr = sqlBuilder.AddSqlQuery("[dbo].[AddBank]");
                var result = SPExecute<BankDTO>(sqlStr, sqlBuilder.paramList.ToArray());

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<BankDTO> UpdateBank(BankDTO bankDTO)

        {
            try
            {

                sqlBuilder.BuildParameter("@BankID", SqlDbType.Int, ParameterDirection.Input, bankDTO.BankId, true);

                sqlBuilder.BuildParameter("@BankName", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.BankName);

                sqlBuilder.BuildParameter("@BranchName", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.BranchName);

                sqlBuilder.BuildParameter("@IFSCCode", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.Ifsccode);

                sqlBuilder.BuildParameter("@Address", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.Address);

                sqlBuilder.BuildParameter("@City", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.City);

                sqlBuilder.BuildParameter("@State", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.State);

                sqlBuilder.BuildParameter("@ContactNumber", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.ContactNumber);

                sqlBuilder.BuildParameter("@EstablishedYear", SqlDbType.Int, ParameterDirection.Input, bankDTO.EstablishedYear);

                sqlBuilder.BuildParameter("@Image", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.Image);

                string sqlStr = sqlBuilder.AddSqlQuery("[dbo].[UpdateBank]");
                var result = SPExecute<BankDTO>(sqlStr, sqlBuilder.paramList.ToArray());

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public async Task<IList<BankDTO>> GetAllBank()

        {
            try
            {

                string sqlStr = sqlBuilder.AddSqlQuery("[dbo].[GetAll]");
                var result = SPExecutes<BankDTO>(sqlStr, sqlBuilder.paramList.ToArray());

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public async Task<BankDTO> Getbyidsp (BankDTO bankDTO)

        {
            try
            {


                sqlBuilder.BuildParameter("@BankName", SqlDbType.NVarChar, ParameterDirection.Input, bankDTO.BankName, true);
                string sqlStr = sqlBuilder.AddSqlQuery("[dbo].[Getbyid]");
                var result = SPExecute<BankDTO>(sqlStr, sqlBuilder.paramList.ToArray());

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public async Task<BankDTO> DeleteBank (BankDTO bankDTO)

        {
            try
            {


                sqlBuilder.BuildParameter("@BankID", SqlDbType.Int, ParameterDirection.Input, bankDTO.BankId, true);
                string sqlStr = sqlBuilder.AddSqlQuery("[dbo].[DeleteBank]");
                var result = SPExecute<BankDTO>(sqlStr, sqlBuilder.paramList.ToArray());

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}