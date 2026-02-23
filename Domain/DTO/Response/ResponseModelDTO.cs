using Domain.Enum;

namespace Domain.DTO.Response
{
    public class ResponseModel
    {
        public object? Data { get; set; }
        public string Message { get; set; }
        public Status Status { get; set; }
        public int StatusCode { get; set; }
        public string AmadeusMessage { get; set; }
    }
}
