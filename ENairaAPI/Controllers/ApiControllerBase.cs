using ENairaAPI.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ENairaAPI.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected readonly NLog.Logger Logger;
        public ApiControllerBase(string controllerName)
        {
            Logger = NLog.LogManager.GetLogger(controllerName);
        }

        protected async Task<ApiResponse<T>> HandleApiOperationAsync<T>(Func<Task<ApiResponse<T>>> action,  [CallerLineNumber] int lineNo = 0, [CallerMemberName] string method = "")
        {
            var apiResponse = new ApiResponse<T> { Status = true, Code = "00", Message = "SUCCESS" };
            try
            {              
                if (!ModelState.IsValid)
                    throw new Exception("There are some errors in your input, please correct them");
                ApiResponse<T> methodResponse = await action.Invoke();
                apiResponse.Data = methodResponse.Data;
                apiResponse.Errors = methodResponse.Errors;
                apiResponse.Message = string.IsNullOrEmpty(methodResponse.Message)
                    ? apiResponse.Message
                    : methodResponse.Message;
                apiResponse.Code = string.IsNullOrEmpty(methodResponse.Code) ? apiResponse.Code : methodResponse.Code;
                var serialized = JsonConvert.SerializeObject(apiResponse);
                Logger.Info($"{method} L{lineNo} Response {serialized}");
            }
            catch (Exception igex)
            {
                Logger.Warn($"/ {method} L{lineNo}  : {igex.Message}");
                apiResponse.Message = igex.Message;
                apiResponse.Code = "09";
            }
            return apiResponse;
        }

    }
}
