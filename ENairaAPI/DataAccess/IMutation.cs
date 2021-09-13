using System.Threading.Tasks;

namespace ENairaAPI.DataAccess
{
    public interface IMutation
    {
        Task<T> ExceuteMutationAsyn<T>(string graphQLQueryType, string completeQueryString);
    }
}
