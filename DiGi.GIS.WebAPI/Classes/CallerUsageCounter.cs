using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// Totals what each caller reads from the GIS routes. The totals are handed out once a period, at the change of the UTC day and at shutdown, to be written to the log. It refuses nothing (DiGi-Organization/DiGi.GIS.WebAPI#117).
    /// </summary>
    public sealed class CallerUsageCounter : IHostedService
    {
        private readonly Lock @lock = new();
        private readonly TimeSpan period;
        private readonly Dictionary<(string Caller, string Route), (long Requests, long Bytes)> totals = [];
        private DateTimeOffset since;

        /// <summary>
        /// Initializes a new instance of the <see cref="CallerUsageCounter"/> class.
        /// </summary>
        /// <param name="period">How long totals are gathered before they are handed out.</param>
        public CallerUsageCounter(TimeSpan period)
        {
            this.period = period;
        }

        /// <summary>
        /// Counts one request.
        /// </summary>
        /// <param name="caller">The account, or how the caller is known when no account is named.</param>
        /// <param name="route">The route template.</param>
        /// <param name="bytes">The number of response bytes.</param>
        /// <param name="dateTimeOffset">The moment of the request.</param>
        /// <returns>The totals of the period that ended before this request, which this request is not part of; empty while the period lasts.</returns>
        public List<CallerUsage> Add(string caller, string route, long bytes, DateTimeOffset dateTimeOffset)
        {
            lock (@lock)
            {
                List<CallerUsage> result = [];
                if (totals.Count != 0 && (dateTimeOffset - since >= period || dateTimeOffset.UtcDateTime.Date != since.UtcDateTime.Date))
                {
                    result = Take();
                }

                if (totals.Count == 0)
                {
                    since = dateTimeOffset;
                }

                _ = totals.TryGetValue((caller, route), out (long Requests, long Bytes) total);
                totals[(caller, route)] = (total.Requests + 1, total.Bytes + bytes);

                return result;
            }
        }

        /// <inheritdoc />
        public Task StartAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken)
        {
            Take().LogCallerUsages();
            return Task.CompletedTask;
        }

        /// <summary>
        /// Hands out the totals gathered so far and starts again from nothing.
        /// </summary>
        /// <returns>One entry for each caller and route.</returns>
        public List<CallerUsage> Take()
        {
            lock (@lock)
            {
                List<CallerUsage> result = [];
                foreach (KeyValuePair<(string Caller, string Route), (long Requests, long Bytes)> keyValuePair in totals)
                {
                    result.Add(new CallerUsage(keyValuePair.Key.Caller, keyValuePair.Key.Route, keyValuePair.Value.Requests, keyValuePair.Value.Bytes, since));
                }

                totals.Clear();
                return result;
            }
        }
    }
}
