using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectA.Domain.Models.HelperModels
{
    public class ResultModel<T>
    {
        public int ResponeCode { get; set; }

        public string ResponseMessage { get; set; } = string.Empty;

        public EnumResponseType ResponseType { get; set; }

        public bool IsSuccess { get; set; }

        public bool IsError { get { return !IsSuccess; } }

        public T? Data { get; set; }

        public static ResultModel<T> Success(T data,int resCode, string resMessage)
        {
            return new ResultModel<T>
            {
                IsSuccess = true,
                ResponeCode = resCode,
                ResponseMessage = resMessage,
                ResponseType = EnumResponseType.Success,
                Data = data

            };
        }

        public static ResultModel<T> ValidationError( int resCode, string resMessage, T? data = default)
        {
            return new ResultModel<T>
            {
                IsSuccess = false,
                ResponeCode = resCode,
                ResponseMessage = resMessage,
                ResponseType = EnumResponseType.ValidationError
            };
        }

        public static ResultModel<T> SystemError( int resCode, string resMessage, T? data = default)
        {
            return new ResultModel<T>
            {
                IsSuccess = false,
                ResponeCode = resCode,
                ResponseMessage = resMessage,
                ResponseType = EnumResponseType.SystemError
            };
        }


        public static ResultModel<T> Pending(int resCode, string resMessage, T? data = default)
        {
            return new ResultModel<T>
            {
                IsSuccess = false,
                ResponeCode = resCode,
                ResponseMessage = resMessage,
                ResponseType = EnumResponseType.Panding
            };
        }
    }

    public enum EnumResponseType
    {
        None,
        Success,
        Panding,
        ValidationError,
        SystemError
    }
    

}
