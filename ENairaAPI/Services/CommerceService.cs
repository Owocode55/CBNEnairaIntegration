using ENairaAPI.DataAccess;
using ENairaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Services
{
    public class CommerceService : ICommerceService
    {
        private const string BearerTokenScheme = "Bearer";
        private readonly IGraphQLClient _client;
        public CommerceService(IGraphQLClient client) => _client = client;
        public async Task<ApiResponse<CommerceLoginData>> CommerceLogin(LoginInput login)
        {
            var loginRequest = new GraphQLRequest
            {
                Query = "query ($input: LoginUserInput!) {walletHolderLogin(input: $input) {token alias needsPasswordReset}}",
                Variables = new LoginRequestENaira() { Input = login }
            };

            var result = await _client.SendQueryAsync<CommerceLoginData>("/commerce/login/graphql", loginRequest);

            return result;
        }
        public async Task<ApiResponse<EnableWithdrawalData>> CommerceEnableWithdrawal(CommerceToken commerceToken)
        {
            var Request = new GraphQLRequest
            {
                Query = "mutation ($input: EnableWithdrawInput!) {enableWithdrawal(input: $input){state expiry message}}",
                Variables = new EnableWithdrawalRequest() { Input = new EnableWithdrawalInput() { EnableWithdrawal = true } }
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, commerceToken.Token);

            var result = await _client.SendQueryAsync<EnableWithdrawalData>("/commerce/graphql", Request);

            return result;
        }

        public async Task<ApiResponse<GetBalanceData>> CommerceGetBalance(CommerceToken commerceToken)
        {
            var Request = new GraphQLRequest
            {
                Query = "query {commerceWalletInfo {currencyCode walletAddress walletBalance kycStatus walletType withdrawalPreauthExpiry withdrawalPreauthState } }",
                
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, commerceToken.Token);

            var result = await _client.SendQueryAsync<GetBalanceData>("/commerce/graphql", Request);

            return result;
        }
        public async Task<ApiResponse<CreateCommerceWithdrawalRequestData>> CreateCommerceWithdrawalRequest(CreateCommerceWithdrawalInputWithToken withdraw)
        {
            var Request = new GraphQLRequest
            {
                Query = "mutation  createCommerceWithdrawalRequest ($request:WithdrawalRequest!) {createCommerceWithdrawalRequest(request: $request){id amount currencyCode currentState insertedAt updatedAt}}",
                Variables = new CreateCommerceWithdrawalData() { Request = new CreateCommerceWithdrawalInput() { Amount = withdraw.Amount, SourceCommerceWalletGuid = withdraw.SourceCommerceWalletGuid, DestinationBranchWalletGuid = withdraw.DestinationBranchWalletGuid, DestinationFundsType = withdraw.DestinationFundsType, ReferenceId = withdraw.ReferenceId } }
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, withdraw.OrganisationToken);

            var result = await _client.SendQueryAsync<CreateCommerceWithdrawalRequestData>("/organization/graphql", Request);

            return result;
        }

        public async Task<ApiResponse<CreateCommerceDepositRequestData>> CreateCommerceDepositRequest(CreateCommerceDepositInputWithToken deposit)
        {
            var Request = new GraphQLRequest
            {
                Query = "mutation createCommerceDepositRequest($request:DepositRequest!) {createCommerceDepositRequest(request:$request){id amount currencyCode currentState}}",

                Variables = new CreateCommerceDepositData() { Request = new CreateCommerceDepositInput() { Amount = deposit.Amount, SourceBranchWalletGuid = deposit.SourceBranchWalletGuid, DestinationCommerceWalletGuid = deposit.DestinationCommerceWalletGuid, SourceFundsType = deposit.SourceFundsType, ReferenceId = deposit.ReferenceId } }
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, deposit.OrganisationToken);

            var result = await _client.SendQueryAsync<CreateCommerceDepositRequestData>("/organization/graphql", Request);

            return result;
        }


        public async Task<ApiResponse<GetCommerceTransactionHistoryFullResponse>> GetCommerceTransactionHistory(GetCommerceTransactionHistoryRequest hist) 
        {
            var Request = new GraphQLRequest
            {
                Query = "query TransactionHistory($first: Int, $after: String,$before: String){allTransaction(first: $first, after: $after,before: $before) {edges {cursor node {guid currencyCode amount feeAmount currentState insertedAt updatedAt type transactionWalletAddress invoiceGuid}}}}",

                Variables = new GetCommerceTransactionHistoryVariable() { First = hist.NumberOfRecord}
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, hist.Token);

            var result = await _client.SendQueryAsync<GetCommerceTransactionHistoryFullResponse>("/commerce/graphql", Request);

            return result;
        }

    }
}
