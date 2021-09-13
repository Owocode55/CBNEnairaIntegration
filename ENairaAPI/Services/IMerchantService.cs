using ENairaAPI.DataAccess;
using ENairaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Services
{
    public interface IMerchantService
    {
        public Task<ApiResponse<MerchantData>> MerchantLogin(MerchantLoginInput login);

        public Task<ApiResponse<GetMerchantBalanceData>> MerchantGetBalance(MerchantToken merchantToken); 
        public Task<ApiResponse<EnableWithdrawalData>> MerchantEnableWithdrawal(MerchantToken merchantToken);

        public Task<ApiResponse<GetMerchantTransactionHistoryFullResponse>> GetMerchantTransactionHistory(GetMerchantTransactionHistoryRequest hist); 
    }
}
