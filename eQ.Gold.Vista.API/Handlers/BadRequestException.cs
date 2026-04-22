namespace eQ.Gold.Vista.API.Handlers
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message) { }
    }
}