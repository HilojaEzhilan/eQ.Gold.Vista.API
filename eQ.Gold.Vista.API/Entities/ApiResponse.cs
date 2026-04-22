namespace eQ.Gold.Vista.API.Entities
{
    public class ApiResponse
    {
        public string? status { get; set; }
        public string? message { get; set; }
        public object? data { get; set; }
        public string? success { get; set; }
    }
}