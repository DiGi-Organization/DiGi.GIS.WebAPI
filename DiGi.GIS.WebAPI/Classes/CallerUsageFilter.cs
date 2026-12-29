using DiGi.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// Counts the requests and response bytes of every route of the controllers of this assembly, per caller. It changes no response and refuses nothing (DiGi-Organization/DiGi.GIS.WebAPI#117).
    /// </summary>
    public sealed class CallerUsageFilter : IAsyncResourceFilter
    {
        private readonly ClientAddressOptions clientAddressOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="CallerUsageFilter"/> class.
        /// </summary>
        /// <param name="clientAddressOptions">Whose word about the address of a caller is taken.</param>
        public CallerUsageFilter(ClientAddressOptions clientAddressOptions)
        {
            this.clientAddressOptions = clientAddressOptions;
        }

        /// <inheritdoc />
        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            CallerUsageCounter? callerUsageCounter = context.HttpContext.RequestServices?.GetService<CallerUsageCounter>();
            if (callerUsageCounter is null || context.ActionDescriptor is not ControllerActionDescriptor controllerActionDescriptor || controllerActionDescriptor.ControllerTypeInfo.Assembly != typeof(CallerUsageFilter).Assembly)
            {
                await next();
                return;
            }

            HttpResponse httpResponse = context.HttpContext.Response;
            Stream stream = httpResponse.Body;
            CountingStream countingStream = new(stream);
            httpResponse.Body = countingStream;
            try
            {
                ResourceExecutedContext resourceExecutedContext = await next();
                if (resourceExecutedContext.Exception is null)
                {
                    // What a formatter left in the writer's buffer belongs to this response.
                    await httpResponse.BodyWriter.FlushAsync(CancellationToken.None);
                }
            }
            finally
            {
                httpResponse.Body = stream;
            }

            // Counting happens after the response and never turns it into a failure.
            string caller;
            try
            {
                caller = await context.HttpContext.CallerAsync(clientAddressOptions, CancellationToken.None);
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the caller could not be identified: {Message}", nameof(CallerUsageFilter), exception.Message);
                caller = "unidentified";
            }

            string route = controllerActionDescriptor.AttributeRouteInfo?.Template ?? $"{controllerActionDescriptor.ControllerName}/{controllerActionDescriptor.ActionName}";

            callerUsageCounter.Add(caller, route, countingStream.Count, DateTimeOffset.UtcNow).LogCallerUsages();
        }
    }
}
