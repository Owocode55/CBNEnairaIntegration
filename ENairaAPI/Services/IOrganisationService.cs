using ENairaAPI.DataAccess;
using ENairaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Services
{
    public interface IOrganisationService 
    {
        public Task<ApiResponse<OrganizationData>> OrganizationLogin(OrganizationLoginInput login);
        public Task<ApiResponse<GetEmployeeDetailData>> OrganizationGetEmployeeDetail(GetEmployeeRequest employee);
        public Task<ApiResponse<RetrieveBranchDetailData>> OrganizationRetrieveBranchDetails(RetrieveBranchRequest branch);
    }
}
