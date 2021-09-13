//using GraphQL.Client.Http;
//using ModernHttpClient;
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Newtonsoft.Json;
//using ENairaAPI.Model;
//using GraphQL.Client.Serializer.Newtonsoft;

//namespace ENairaAPI.DataAccess
//{
//    public sealed class Query : IQuery
//    {
//        private readonly GraphQLHttpClient graphQLHttpClient;

//        public Query()
//        {
//            var graphQLOptions = new GraphQLHttpClientOptions
//            {
//                EndPoint = new Uri("https://api.demo.bittcbdc.com/commerce/login/graphql"),
//                HttpMessageHandler = new NativeMessageHandler(),
//            };

//            graphQLHttpClient = new GraphQLHttpClient(graphQLOptions, new NewtonsoftJsonSerializer());
//        }


//        public async Task<List<T>> ExceuteQueryReturnListAsyn<T>(string graphQLQueryType, string completeQueryString)
//        {
//            try
//            {
//                var request = new GraphQLRequest
//                {
//                    Query = completeQueryString,
//                    Variables = new object()

//                };

//                var response = await graphQLHttpClient.SendQueryAsync<object>(request);

//                var stringResult = response.Data.ToString();
//                stringResult = stringResult.Replace($"\"{graphQLQueryType}\":", string.Empty);
//                stringResult = stringResult.Remove(0, 1);
//                stringResult = stringResult.Remove(stringResult.Length - 1, 1);

//                var result = JsonConvert.DeserializeObject<List<T>>(stringResult);

//                return result;
//            }
//            catch (Exception ex)
//            {
//                throw;
//            }
//        }

//        public async Task<T> ExceuteQueryAsyn<T>(string graphQLQueryType, string completeQueryString)
//        {
//            try
//            {
//                var request = new GraphQLRequest
//                {
//                    Query = completeQueryString
//                };

//                var response = await graphQLHttpClient.SendQueryAsync<object>(request);

//                var stringResult = response.Data.ToString();
//                stringResult = stringResult.Replace($"\"{graphQLQueryType}\":", string.Empty);
//                stringResult = stringResult.Remove(0, 1);
//                stringResult = stringResult.Remove(stringResult.Length - 1, 1);

//                var result = JsonConvert.DeserializeObject<T>(stringResult);

//                return result;
//            }
//            catch (Exception ex)
//            {
//                throw;
//            }
//        }

//        public async Task<T> ExceuteQueryWithVariableAsyn<T>(string loginQuery, CommerceLoginRequest loginRequest)
//        {
//            try
//            {
//                var request = new GraphQLRequest
//                {
//                    Query = loginQuery,
//                    Variables = loginRequest
//                };

//                var response = await graphQLHttpClient.SendQueryAsync<T>(request);

//                var stringResult = response.Data.ToString();

//                var result = JsonConvert.DeserializeObject<T>(stringResult);

//                return result;
//            }
//            catch (Exception ex)
//            {
//                throw;
//            }
//        }
//    }
//}

