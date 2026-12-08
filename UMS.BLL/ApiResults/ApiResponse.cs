namespace UMS.BLL.ApiResults
{
    public class ApiResponse
    {
        public ApiResponseCode Status { get; set; }

        public string? Message { get; set; }

        public object? Data { get; set; }

        public ApiResponse(
            object? data = null,
            string? message = null,
            ApiResponseCode status = ApiResponseCode.Success)
        {
            Data = data;
            Message = message;
            Status = status;
        }
    }
}