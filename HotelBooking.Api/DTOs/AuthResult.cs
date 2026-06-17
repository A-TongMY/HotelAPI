namespace HotelBooking.Api.DTOs
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public static AuthResult SuccessResult(object data = null, string message = "Operation successful")
            => new() { Success = true, Message = message, Data = data };

        public static AuthResult FailureResult(string message)
            => new() { Success = false, Message = message, Data = null };
    }
}