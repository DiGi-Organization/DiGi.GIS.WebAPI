using DiGi.Core.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// How many buildings of one county polygon part have a footprint from each geometry source (DiGi-Organization/DiGi.GIS.WebAPI#110).
    /// <para>The sources are keyed by the name of the <see cref="GIS.Enums.BuildingGeometrySource"/> value, so the answer reads without the enum. <see cref="Counts"/> and <see cref="NotLoadedCount"/> add up to the buildings stored for the part.</para>
    /// </summary>
    public class Building2DGeometrySourceCountResult : SerializableResult
    {
        [JsonInclude, JsonPropertyName(nameof(Counts))]
        private readonly Dictionary<string, long> counts = [];

        [JsonInclude, JsonPropertyName(nameof(CountyId))]
        private readonly int countyId;

        [JsonInclude, JsonPropertyName(nameof(NotLoadedCount))]
        private readonly long notLoadedCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="Building2DGeometrySourceCountResult"/> class.
        /// </summary>
        /// <param name="countyId">The identifier of the county polygon part counted.</param>
        /// <param name="counts">The number of buildings of each geometry source, keyed by the name of the source.</param>
        /// <param name="notLoadedCount">The number of buildings that hold no geometry source.</param>
        public Building2DGeometrySourceCountResult(int countyId, IReadOnlyDictionary<string, long>? counts, long notLoadedCount)
        {
            this.countyId = countyId;
            this.counts = [];
            foreach (KeyValuePair<string, long> keyValuePair in counts ?? new Dictionary<string, long>())
            {
                this.counts[keyValuePair.Key] = keyValuePair.Value;
            }

            this.notLoadedCount = notLoadedCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Building2DGeometrySourceCountResult"/> class by copying an existing one.
        /// </summary>
        /// <param name="building2DGeometrySourceCountResult">The <see cref="Building2DGeometrySourceCountResult"/> to copy from.</param>
        public Building2DGeometrySourceCountResult(Building2DGeometrySourceCountResult? building2DGeometrySourceCountResult)
            : base(building2DGeometrySourceCountResult)
        {
            if (building2DGeometrySourceCountResult is not null)
            {
                countyId = building2DGeometrySourceCountResult.countyId;
                counts = new Dictionary<string, long>(building2DGeometrySourceCountResult.counts);
                notLoadedCount = building2DGeometrySourceCountResult.notLoadedCount;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Building2DGeometrySourceCountResult"/> class from a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The <see cref="JsonObject"/> containing the serialized data.</param>
        public Building2DGeometrySourceCountResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of buildings of each geometry source, keyed by the name of the <see cref="GIS.Enums.BuildingGeometrySource"/> value. Every source has an entry, zero included.
        /// </summary>
        [JsonIgnore]
        public Dictionary<string, long> Counts => new(counts);

        /// <summary>
        /// Gets the identifier of the county polygon part counted.
        /// </summary>
        [JsonIgnore]
        public int CountyId => countyId;

        /// <summary>
        /// Gets the number of buildings that hold no geometry source: not yet backfilled, or stored from a source that states none.
        /// </summary>
        [JsonIgnore]
        public long NotLoadedCount => notLoadedCount;
    }
}
