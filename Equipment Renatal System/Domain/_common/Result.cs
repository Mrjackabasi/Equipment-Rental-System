using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain._common
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public T Data { get; set; }


        public static Result<T> Success(string message, T? data=default) => new()

        {
            Data = data,
            IsSuccess = true,
            Message = message

        };
        public static Result<T> Failure(string message, T? data=default) => new() { IsSuccess = false, Message = message, Data = data };




    }
}
