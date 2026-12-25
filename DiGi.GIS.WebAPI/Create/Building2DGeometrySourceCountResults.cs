using DiGi.GIS.Enums;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Gathers the stored counts into one result per county polygon part, ordered by part (DiGi-Organization/DiGi.GIS.WebAPI#110).
        /// <para>Each result counts every geometry source, zero included, and reports the rows holding none as <see cref="Building2DGeometrySourceCountResult.NotLoadedCount"/>.</para>
        /// </summary>
        /// <param name="building2DGeometrySourceSummaryResults">The counts per county part and source.</param>
        /// <returns>One result per county part present in <paramref name="building2DGeometrySourceSummaryResults"/>, or <see langword="null"/> when it is null.</returns>
        public static List<Building2DGeometrySourceCountResult>? Building2DGeometrySourceCountResults(this IEnumerable<Building2DGeometrySourceSummaryResult>? building2DGeometrySourceSummaryResults)
        {
            if (building2DGeometrySourceSummaryResults is null)
            {
                return null;
            }

            List<Building2DGeometrySourceCountResult> result = [];
            foreach (IGrouping<int, Building2DGeometrySourceSummaryResult> grouping in building2DGeometrySourceSummaryResults.Where(x => x is not null).GroupBy(x => x.CountyId).OrderBy(x => x.Key))
            {
                Dictionary<string, long> counts = [];
                foreach (BuildingGeometrySource buildingGeometrySource in Enum.GetValues<BuildingGeometrySource>())
                {
                    if (buildingGeometrySource != BuildingGeometrySource.Undefined)
                    {
                        counts[buildingGeometrySource.ToString()] = 0;
                    }
                }

                long notLoadedCount = 0;
                foreach (Building2DGeometrySourceSummaryResult building2DGeometrySourceSummaryResult in grouping)
                {
                    if (building2DGeometrySourceSummaryResult.GeometrySource == BuildingGeometrySource.Undefined)
                    {
                        notLoadedCount += building2DGeometrySourceSummaryResult.Count;
                        continue;
                    }

                    // A value this build does not name is kept under its number rather than dropped, so the counts still add up.
                    string name = building2DGeometrySourceSummaryResult.GeometrySource.ToString();
                    counts[name] = (counts.TryGetValue(name, out long count) ? count : 0) + building2DGeometrySourceSummaryResult.Count;
                }

                result.Add(new Building2DGeometrySourceCountResult(grouping.Key, counts, notLoadedCount));
            }

            return result;
        }
    }
}
