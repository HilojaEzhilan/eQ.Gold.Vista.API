namespace eQ.Gold.Vista.API.Logger
{
    public class ApiLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiLoggingMiddleware> _logger;

        public ApiLoggingMiddleware(RequestDelegate next, ILogger<ApiLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var requestTime = DateTime.UtcNow;
            var request = context.Request;

            var logText = $"[{requestTime:yyyy-MM-dd HH:mm:ss}] " +
                          $"Method: {request.Method}, " +
                          $"Path: {request.Path}, " +
                          $"Query: {request.QueryString}";

            try
            {
                await _next(context);
                var responseStatusCode = context.Response.StatusCode;
                logText += $", StatusCode: {responseStatusCode}";
            }
            catch (Exception ex)
            {
                logText += $", Exception: {ex.Message}";
                throw;
            }
            finally
            {
                LogToFile(logText, requestTime);
            }
        }
        private void LogToFile(string logText, DateTime requestTime)
        {
            var logDir = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);
            var logFilePath = Path.Combine(logDir, $"ApiLog_{requestTime:yyyy-MM-dd}.txt");
            File.AppendAllText(logFilePath, logText + Environment.NewLine);
        }
    }
}