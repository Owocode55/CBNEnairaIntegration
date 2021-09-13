using ENairaAPI.DataAccess;
using ENairaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ENairaAPI.Services
{
    public interface ICommerceService
    {
        public Task<ApiResponse<CommerceLoginData>> CommerceLogin(LoginInput login);
        public Task<ApiResponse<EnableWithdrawalData>> CommerceEnableWithdrawal(CommerceToken commerceToken);
        public Task<ApiResponse<GetBalanceData>> CommerceGetBalance(CommerceToken commerceToken); 
        
        public Task<ApiResponse<CreateCommerceWithdrawalRequestData>> CreateCommerceWithdrawalRequest(CreateCommerceWithdrawalInputWithToken withdraw);

        public Task<ApiResponse<CreateCommerceDepositRequestData>> CreateCommerceDepositRequest(CreateCommerceDepositInputWithToken deposit);

        public Task<ApiResponse<GetCommerceTransactionHistoryFullResponse>> GetCommerceTransactionHistory(GetCommerceTransactionHistoryRequest hist);
    }

}
