namespace DontNetCore_ExceptionHandling
{
    public class ErrorResponse
    {
        public string TraceId { get; set; }  // Helps correlate logs in microservices
        public string Message { get; set; }
        public string Details { get; set; }
    }


}
