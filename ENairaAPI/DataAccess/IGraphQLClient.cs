using System.Threading.Tasks;

namespace ENairaAPI.DataAccess
{
    public interface IGraphQLClient
    {
        Task<ApiResponse<TResponse>> SendQueryAsync<TResponse>(string requestUrl, GraphQLRequest request);
        void AddAuthorizationHeader(string scheme, string token);
    }
}