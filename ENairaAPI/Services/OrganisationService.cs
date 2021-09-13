using ENairaAPI.DataAccess;
using ENairaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Services
{
    public class OrganisationService : IOrganisationService
    {
        private const string BearerTokenScheme = "Bearer";
        private readonly IGraphQLClient _client;
        public OrganisationService(IGraphQLClient client) => _client = client;
        public async Task<ApiResponse<OrganizationData>> OrganizationLogin(OrganizationLoginInput login)
        {
            var loginRequest = new GraphQLRequest
            {
                Query = "query($input: LoginUserInput!) { login(input: $input){token refreshToken}}",
                Variables = new OrganizationLoginRequestENaira() { Input = login }
            };

            var result = await _client.SendQueryAsync<OrganizationData>("/organization/login/graphql", loginRequest);

            return result;
        }
        public async Task<ApiResponse<GetEmployeeDetailData>> OrganizationGetEmployeeDetail(GetEmployeeRequest employee)
        {
            var Request = new GraphQLRequest
            {
                Query = "query {getEmployeeDetails(guid:" + "\"" + employee.EmployeeID + "\"){branchGuid}}",
                Variables = new GetEmployeeDetailRequest() { Input = new GetEmployeeDetailInput() { Guid = "guid" } }
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, employee.OrganisationToken);

            var result = await _client.SendQueryAsync<GetEmployeeDetailData>("/organization/graphql", Request);

            return result;
        }
        public async Task<ApiResponse<RetrieveBranchDetailData>> OrganizationRetrieveBranchDetails(RetrieveBranchRequest branch)
        {
            var Request = new GraphQLRequest
            {
                Query = "query {retrieveBranchDetails(guid:" + "\"" + branch.BranchID + "\"){branchName branchWallet {balance guid}}}",
                Variables = new RetrieveBranchDetailRequest() { Guid = branch.BranchID }
            };

            _client.AddAuthorizationHeader(BearerTokenScheme, branch.OrganisationToken);

            var result = await _client.SendQueryAsync<RetrieveBranchDetailData>("/organization/graphql", Request);

            return result;
        }
    }
}
