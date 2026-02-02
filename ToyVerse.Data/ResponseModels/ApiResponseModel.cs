using System;

namespace ToyVerse.Data.ResponseModels
{
    public class ApiResponseModel
    {
        public ApiResponseModel(
            string message,
            object result,
            bool isSuccess = false,
            bool isError = false)
        {
            IsSuccess = isSuccess;
            Message = message;
            Result = result;
            IsError = isError;
        }

        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; }
        public object Result { get; set; }
        public bool IsError { get; set; } = false;
    }
}
