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
    public class CommerceController : ApiControllerBase
    {
        private readonly ILogger<CommerceController> _logger;
        private readonly ICommerceService _commerceservice;

     
        public CommerceController(ILogger<CommerceController> logger, ICommerceService commerceservice) : base(nameof(CommerceController))
        {
            _logger = logger;
            _commerceservice = commerceservice;
        }

        [HttpPost]
        [Route("commerce/login")]
        public async Task<ApiResponse<CommerceLoginData>> CommerceLogin(LoginInput login)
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
                var data = await _commerceservice.CommerceLogin(login);
                return data;
            });
        }

        [HttpPost]
        [Route("commerce/enable-withdrawal")]
        public async Task<ApiResponse<EnableWithdrawalData>> CommerceEnableWithdrawal(CommerceToken commerceToken)
        {
            if (commerceToken != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(commerceToken)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }

            return await HandleApiOperationAsync(async () =>
            {
                var data = await _commerceservice.CommerceEnableWithdrawal(commerceToken);
                return data;
            });
        }

        [HttpPost]
        [Route("commerce/get-balance")]
        public async Task<ApiResponse<GetBalanceData>> CommerceGetBalance(CommerceToken commerceToken)
        {
            if (commerceToken != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(commerceToken)}"); 
            }
            else
            {
                Logger.Info($"Request is empty");
            }

            return await HandleApiOperationAsync(async () =>
            {
                var data = await _commerceservice.CommerceGetBalance(commerceToken);
                return data;
            });
        }

        [HttpPost]
        [Route("commerce/get-transaction-history")]
        public async Task<ApiResponse<GetCommerceTransactionHistoryFullResponse>> GetCommerceTransactionHistory(GetCommerceTransactionHistoryRequest hist)
        {
            if (hist != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(hist)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }

            return await HandleApiOperationAsync(async () =>
            {
                var data = await _commerceservice.GetCommerceTransactionHistory(hist);
                return data;
            });
        }


        [HttpPost]
        [Route("commerce/create-withdrawal-request")]
        public async Task<ApiResponse<CreateCommerceWithdrawalRequestData>> CreateCommerceWithdrawalRequest(CreateCommerceWithdrawalInputWithToken withdraw)
        {
            if (withdraw != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(withdraw)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }
            return await HandleApiOperationAsync(async () =>
            {
                var data = await _commerceservice.CreateCommerceWithdrawalRequest(withdraw);
                return data;
            });
        }


        [HttpPost]
        [Route("commerce/create-deposit-request")]
        public async Task<ApiResponse<CreateCommerceDepositRequestData>> CreateCommerceDepositRequest(CreateCommerceDepositInputWithToken deposit)
        {
            if (deposit != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(deposit)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }
            return await HandleApiOperationAsync(async () =>
            {
                var data = await _commerceservice.CreateCommerceDepositRequest(deposit);
                return data;
            });
        }

    }
}
