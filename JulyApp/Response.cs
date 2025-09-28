using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JulyApp
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public ApiResponse(T data, string message = "")
        {
            Success = true;
            Message = message;
            Data = data;
            Errors = null;
        }

        public ApiResponse(string message, List<string>? errors = null)
        {
            Success = false;
            Message = message;
            Errors = errors ?? new List<string>();
        }
    }




    //public class Response<T>
    //{
    //    public string Message {  get; set; }
    //    public bool Status { get; set; }
    //    public T? Result { get; set; }
        

    //    public static T ReponseMessage(string Messege, bool Status)
    //    {
    //        return ;
    //    }
    //}
}
