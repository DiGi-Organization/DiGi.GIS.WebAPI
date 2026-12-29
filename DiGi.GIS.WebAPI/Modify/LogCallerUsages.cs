using DiGi.GIS.WebAPI.Classes;
using System.Collections.Generic;
using System.Globalization;

namespace DiGi.GIS.WebAPI
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes one log line for each entry. <c>Scripts/ReadCallerUsage.ps1</c> reads these lines, so their wording is a contract with it.
        /// </summary>
        /// <param name="callerUsages">The totals to write.</param>
        public static void LogCallerUsages(this IEnumerable<CallerUsage>? callerUsages)
        {
            if (callerUsages is null)
            {
                return;
            }

            foreach (CallerUsage callerUsage in callerUsages)
            {
                Serilog.Modify.Log("{Type}: caller {Caller}, route {Route}, requests {Requests}, bytes {Bytes}, since {Since}", nameof(CallerUsage), callerUsage.Caller, callerUsage.Route, callerUsage.Requests, callerUsage.Bytes, callerUsage.Since.UtcDateTime.ToString("O", CultureInfo.InvariantCulture));
            }
        }
    }
}
