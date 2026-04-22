namespace eQ.Gold.Vista.API.Handlers
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}