using System;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// What one caller read from one route between two moments.
    /// </summary>
    public sealed class CallerUsage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CallerUsage"/> class.
        /// </summary>
        /// <param name="caller">The account, or how the caller is known when no account is named.</param>
        /// <param name="route">The route template.</param>
        /// <param name="requests">The number of requests.</param>
        /// <param name="bytes">The number of response bytes, before compression.</param>
        /// <param name="since">The moment counting began.</param>
        public CallerUsage(string caller, string route, long requests, long bytes, DateTimeOffset since)
        {
            Caller = caller;
            Route = route;
            Requests = requests;
            Bytes = bytes;
            Since = since;
        }

        /// <summary>
        /// Gets the number of response bytes, before compression.
        /// </summary>
        public long Bytes { get; }

        /// <summary>
        /// Gets the account, or how the caller is known when no account is named.
        /// </summary>
        public string Caller { get; }

        /// <summary>
        /// Gets the number of requests.
        /// </summary>
        public long Requests { get; }

        /// <summary>
        /// Gets the route template.
        /// </summary>
        public string Route { get; }

        /// <summary>
        /// Gets the moment counting began.
        /// </summary>
        public DateTimeOffset Since { get; }
    }
}
