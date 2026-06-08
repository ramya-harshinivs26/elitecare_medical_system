namespace MedicalInsurance.Application.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public ApiResponse()
        {
        }

        public ApiResponse(
            bool success,
            string message,
            T? data)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> Failure(
            string message)
        {
            return new ApiResponse<T>(
                false,
                message,
                default);
        }

        public static ApiResponse<T> SuccessResponse(
            T data,
            string message)
        {
            return new ApiResponse<T>(
                true,
                message,
                data);
        }
    }
}