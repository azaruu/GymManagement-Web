namespace GymApp.API.Responses
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string StatusMessage { get; set; } = string.Empty;
        public T? Data { get; set; }
        public int StatusCode { get; set; }

        public ApiResponse() { }

        public ApiResponse(bool success, string statusmessage, T? data, int statuscode)
        {
            IsSuccess = success;
            StatusMessage = statusmessage;
            Data = data;
            StatusCode = statuscode;
        }
    }
}

