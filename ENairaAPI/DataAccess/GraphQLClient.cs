using ENairaAPI.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ENairaAPI.DataAccess
{
    public class GraphQLClient : IGraphQLClient
    {
        private readonly HttpClient _client;
        protected readonly NLog.Logger Logger;
        public GraphQLClient(HttpClient client)
        {
            _client = client; 
            Logger = NLog.LogManager.GetLogger(nameof(GraphQLClient));
        }

        public async Task<ApiResponse<TResponse>> SendQueryAsync<TResponse>(string requestUrl, GraphQLRequest request)
        {
            var apiResponse = new ApiResponse<TResponse> { Status = true, Code = "00", Message = "SUCCESS" };
            try
            {
                if(request != null && !requestUrl.Contains("login"))
                {
                    Logger.Info($"About calling Enaira service {requestUrl} with request {JsonConvert.SerializeObject(request)}");
                }
                
                var response = await _client.PostAsJsonAsync(requestUrl, request);
                response.EnsureSuccessStatusCode();
                apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
                if (apiResponse == null)
                {
                    Logger.Info($"Response from Enaira service {requestUrl} is null");
                    apiResponse.Status = false;
                    apiResponse.Code = "05";
                    apiResponse.Message = "No response from ENaira service";
                }
                else if (apiResponse != null)
                {
                    Logger.Info($"Response from Enaira service {requestUrl} is {JsonConvert.SerializeObject(apiResponse)}");
                }
                if (apiResponse != null && apiResponse.Errors != null && apiResponse.Errors.Count > 0)
                {
                   
                    apiResponse.Status = false;
                    apiResponse.Code = "05";
                    apiResponse.Message = apiResponse.Errors.FirstOrDefault().Message;
                }
                return apiResponse;
            }
            catch (Exception Ex)
            {
                Logger.Info($"An Error occurred calling Enaira service {requestUrl} is {Ex.Message}");
                apiResponse.Status = false;
                apiResponse.Code = "09";
                apiResponse.Message = Ex.Message;
                return apiResponse;
            }
        }

        public void AddAuthorizationHeader(string scheme, string token)
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(scheme, token);
        }
    }

    public class GraphQLRequest
    {
        public string Query { get; set; }
        public object Variables { get; set; }
    }

    public class ApiResponse<TData>
    {
        public bool Status { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public TData Data { get; set; }
        public List<Error> Errors { get; set; }
    }
}
