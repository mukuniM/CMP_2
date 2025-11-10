using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Application_Layer.Interfaces
{
    public interface IDataAccess
    {
        Task<T> LoadMultipleAsync<T>(
            string sqlStatement,
            string connectionStringName,
            Func<SqlMapper.GridReader, Task<T>> map,
            bool isStoredProcedure = false
        );

        Task<List<T>> LoadDataAsync<T, U>(string sqlStatement, U parameters, string connectionStringName, bool isStoredProcedure = false);
        Task<int> SaveDataAsync<T>(string sqlStatement, T parameters, string connectionStringName, bool isStoredProcedure = false);
    }
}
