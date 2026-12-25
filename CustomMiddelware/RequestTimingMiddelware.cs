using System.Diagnostics;

namespace MVC_Sesssion_01.CustomMiddelware
{
    public class RequestTimingMiddelware
    {
        private readonly RequestDelegate _next;
        public RequestTimingMiddelware (RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var watch = Stopwatch.StartNew();
            await _next.Invoke(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path} - {watch.ElapsedMilliseconds}");
        }
    }
}
