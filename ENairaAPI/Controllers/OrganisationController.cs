using ENairaAPI.DataAccess;
using ENairaAPI.Model;
using ENairaAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Controllers
{
    [ApiController]
    [Route("api/v1/enaira")]
    public class OrganisationController : ApiControllerBase
    {
       
        private readonly IOrganisationService _organisationservice;

        public OrganisationController( IOrganisationService organisationservice) : base(nameof(OrganisationController))
        {
            _organisationservice = organisationservice;
        }

        [HttpPost]
        [Route("organisations/login")]
        public async Task<ApiResponse<OrganizationData>> OrganizationLogin(OrganizationLoginInput login)
        {
            if (login != null)
            {
                Logger.Info($"Request {login}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }
            return await HandleApiOperationAsync(async () =>
            {
                var data = await _organisationservice.OrganizationLogin(login);
                return data;
            });

        }

        [HttpPost]
        [Route("organisations/employees")]
        public async Task<ApiResponse<GetEmployeeDetailData>> OrganizationGetEmployeeDetail(GetEmployeeRequest employee)
        {
            if (employee != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(employee)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }
            return await HandleApiOperationAsync(async () =>
            {
                var data = await _organisationservice.OrganizationGetEmployeeDetail(employee);
                return data;
            });
        }

        [HttpPost]
        [Route("organisations/branch-details")]
        public async Task<ApiResponse<RetrieveBranchDetailData>> OrganizationRetrieveBranchDetails(RetrieveBranchRequest branch)
        {
            if (branch != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(branch)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }
            return await HandleApiOperationAsync(async () =>
            {
                var data = await _organisationservice.OrganizationRetrieveBranchDetails(branch);
                return data;
            });
        }
    }
}
