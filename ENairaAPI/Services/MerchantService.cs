using ENairaAPI.DataAccess;
using ENairaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Services
{
    public class MerchantService : IMerchantService
    {
        private const string BearerTokenScheme = "Bearer";
        private readonly IGraphQLClient _client;
        public MerchantService(IGraphQLClient client) => _client = client;
        public async Task<ApiResponse<MerchantData>> MerchantLogin(MerchantLoginInput login)
        {
            var loginRequest = new GraphQLRequest
            {
                Query = "query ($input: UsernameLoginUserInput!) {login(input: $input) {token alias needsPasswordReset }}",
                Variables = new MerchantLoginRequestENaira() { Input = login }
            };

            var result = await _client.SendQueryAsync<MerchantData>("/merchant/login/graphql", loginRequest);

            return result;
        }
        public async Task<ApiResponse<EnableWithdrawalData>> MerchantEnableWithdrawal(MerchantToken merchantToken)
        {
            var Request = new GraphQLRequest
            {
                Query = "mutation ($input: EnableWithdrawInput!) {enableWithdrawal(input: $input){state expiry message}}",
                Variables = new EnableWithdrawalRequest() { Input = new EnableWithdrawalInput() { EnableWithdrawal = true } }
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, merchantToken.Token);

            var result = await _client.SendQueryAsync<EnableWithdrawalData>("/merchant/graphql", Request);

            return result;
        }

        public async Task<ApiResponse<GetMerchantBalanceData>> MerchantGetBalance(MerchantToken merchantToken)
        {
            var Request = new GraphQLRequest
            {
                Query = "query { getMerchantWallet{balance guid label published alias withdrawalPreauthExpiry withdrawalPreauthState} }"
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, merchantToken.Token);

            var result = await _client.SendQueryAsync<GetMerchantBalanceData>("/merchant/graphql", Request);

            return result;
        }


        public async Task<ApiResponse<GetMerchantTransactionHistoryFullResponse>> GetMerchantTransactionHistory(GetMerchantTransactionHistoryRequest hist)
        {
            var Request = new GraphQLRequest
            {
                Query = "query MerchantTransactionHistory($first: Int, $after: String,$before: String){allTransactionsForMerchant(first: $first, after: $after,before: $before) {edges {cursor node {guid currencyCode amount feeAmount currentState insertedAt updatedAt type transactionWalletAddress invoiceGuid}}}}",

                Variables = new GetMerchantTransactionHistoryVariable() { First = hist.NumberOfRecord }
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, hist.Token);

            var result = await _client.SendQueryAsync<GetMerchantTransactionHistoryFullResponse>("/merchant/graphql", Request);

            return result;
        }

    }
}
