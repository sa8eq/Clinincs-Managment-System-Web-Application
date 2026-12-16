using System;

namespace CMSLogic
{
    public enum enServiceErrorType
    {
        None = 0,
        Validation = 1,
        NotFound = 2,
        Conflict = 3,
        Unexpected = 4
    }

    public class ServiceResult
    {
        public bool IsSuccess { get; protected set; }
        public string? ErrorMessage { get; protected set; }
        public enServiceErrorType ErrorType { get; protected set; }

        protected ServiceResult(bool isSuccess, string? errorMessage, enServiceErrorType errorType)
        {
            this.IsSuccess = isSuccess;
            this.ErrorMessage = errorMessage;
            this.ErrorType = errorType;
        }

        public static ServiceResult Success()
        {
            return new ServiceResult(true, null, enServiceErrorType.None);
        }

        public static ServiceResult Failure(string errorMessage, enServiceErrorType errorType = enServiceErrorType.Validation)
        {
            return new ServiceResult(false, errorMessage, errorType);
        }
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; private set; }

        private ServiceResult(bool isSuccess, T? data, string? errorMessage, enServiceErrorType errorType)
            : base(isSuccess, errorMessage, errorType)
        {
            this.Data = data;
        }

        public static ServiceResult<T> Success(T data)
        {
            return new ServiceResult<T>(true, data, null, enServiceErrorType.None);
        }

        public new static ServiceResult<T> Failure(string errorMessage, enServiceErrorType errorType = enServiceErrorType.Validation)
        {
            return new ServiceResult<T>(false, default(T), errorMessage, errorType);
        }
    }
}