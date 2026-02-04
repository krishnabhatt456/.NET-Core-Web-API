using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DAL.SQLHelper
{
    public class SqlBuilder
    {
        public List<SqlParameter> paramList;
        public SqlBuilder()
        {
            paramList = new List<SqlParameter>();
        }
        public void BuildParameter(string paramName, SqlDbType sqlDbtype, ParameterDirection direction, object paramValue, bool clearParameterList = false)
        {

            //Check for previous list of paramter
            if (clearParameterList)
            {

                paramList.Clear();

            }

            //Adding Parameter in list
            paramList.Add(new SqlParameter()
            {

                ParameterName = paramName,
                SqlDbType = sqlDbtype,
                Direction = direction,
                SqlValue = paramValue

            });

        }
        /// <summary>
        /// this method is used to Add Sql query string along with parameters passed used basically in Stored procedure
        /// </summary>
        /// <param name="sqlStr"></param>
        /// <returns>It return SP along paramter name</returns>
        public string AddSqlQuery(string sqlStr)
        {

            sqlStr += " " + GetParameterName();

            return sqlStr;

        }
        /// <summary>
        /// This method is used to  Get String of added parameters in List
        /// </summary>
        /// <returns>It returns parameter Name strinh</returns>
        private string GetParameterName()
        {

            var parmeterString = "";

            if (paramList.Count > 0)
            {

                foreach (var parameter in paramList)
                {

                    if (parmeterString.Equals(""))
                    {

                        parmeterString += parameter.ParameterName;

                    }
                    else
                    {

                        parmeterString += "," + parameter.ParameterName;
                    }
                }

            }

            return parmeterString;

        }
        /// <summary>
        /// this method is used to Clear Parameter from paramter list
        /// </summary>
        public void ClearParameter()
        {

            paramList.Clear();

        }
    }
}
