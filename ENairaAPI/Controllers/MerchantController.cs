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
    public class MerchantController : ApiControllerBase
    {
        private readonly ILogger<MerchantController> _logger;
        private readonly IMerchantService _merchantservice;

        public MerchantController(ILogger<MerchantController> logger, IMerchantService merchantservice) : base(nameof(MerchantController))
        {
            _logger = logger;
            _merchantservice = merchantservice;
        }

        [HttpPost]
        [Route("merchants/login")]
        public async Task<ApiResponse<MerchantData>> MerchantLogin(MerchantLoginInput login)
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
                var data = await _merchantservice.MerchantLogin(login);
                return data;
            });
        }

        [HttpPost]
        [Route("merchants/get-balance")]
        public async Task<ApiResponse<GetMerchantBalanceData>> MerchantGetBalance(MerchantToken merchantToken)
        {
            if (merchantToken != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(merchantToken)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }
            return await HandleApiOperationAsync(async () =>
            {
                var data = await _merchantservice.MerchantGetBalance(merchantToken);
                return data;
            });
        }



        [HttpPost]
        [Route("merchants/get-transaction-history")]
        public async Task<ApiResponse<GetMerchantTransactionHistoryFullResponse>> GetMerchantTransactionHistory(GetMerchantTransactionHistoryRequest hist)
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
                var data = await _merchantservice.GetMerchantTransactionHistory(hist);
                return data;
            });
        }


        [HttpPost]
        [Route("merchants/enable-withdrawal")]
        public async Task<ApiResponse<EnableWithdrawalData>> MerchantEnableWithdrawal(MerchantToken merchantToken)
        {
            if (merchantToken != null)
            {
                Logger.Info($"Request {JsonConvert.SerializeObject(merchantToken)}");
            }
            else
            {
                Logger.Info($"Request is empty");
            }
            return await HandleApiOperationAsync(async () =>
            {
                var data = await _merchantservice.MerchantEnableWithdrawal(merchantToken);
                return data;
            });
        }


    }
}
