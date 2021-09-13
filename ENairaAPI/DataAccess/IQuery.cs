using ENairaAPI.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ENairaAPI.DataAccess
{
    public interface IQuery
    {
        Task<List<T>> ExceuteQueryReturnListAsyn<T>(string graphQLQueryType, string completeQueryString);
        Task<T> ExceuteQueryAsyn<T>(string graphQLQueryType, string completeQueryString);
        Task<T> ExceuteQueryWithVariableAsyn<T>(string completeQueryString, LoginRequest var);
    }
}
