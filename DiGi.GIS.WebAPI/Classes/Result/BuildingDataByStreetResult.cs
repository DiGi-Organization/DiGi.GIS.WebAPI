using DiGi.Core.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// The answer of <c>POST gis/buildingdata/bystreet</c>: the street the request resolved to, how many address points and buildings it holds, how many of those buildings match the filters, and optionally the matching building rows.
    /// <para><see cref="AddressPoints"/> counts every PRG address point of the street, matched or not; <see cref="Buildings"/> counts the distinct buildings those points are matched to; <see cref="Count"/> counts the <c>building_data</c> rows of those buildings that match the filters - a building with no <c>building_data</c> row is never counted, so without filters <see cref="Count"/> may be below <see cref="Buildings"/>. A building on the street with no address point on it is not reached.</para>
    /// </summary>
    public class BuildingDataByStreetResult : SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(StreetName))]
        private readonly string? streetName;

        [JsonInclude, JsonPropertyName(nameof(LocalityName))]
        private readonly string? localityName;

        [JsonInclude, JsonPropertyName(nameof(SIMC))]
        private readonly string? simc;

        [JsonInclude, JsonPropertyName(nameof(ULIC))]
        private readonly string? ulic;

        [JsonInclude, JsonPropertyName(nameof(CountyIds))]
        private readonly List<int>? countyIds;

        [JsonInclude, JsonPropertyName(nameof(AddressPoints))]
        private readonly int addressPoints;

        [JsonInclude, JsonPropertyName(nameof(Buildings))]
        private readonly int buildings;

        [JsonInclude, JsonPropertyName(nameof(Count))]
        private readonly long count;

        [JsonInclude, JsonPropertyName(nameof(Items))]
        private readonly List<BuildingDataByStreetItem>? items;

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetResult"/> class.
        /// </summary>
        /// <param name="streetName">The street name, or null for a locality without streets.</param>
        /// <param name="localityName">The locality name.</param>
        /// <param name="simc">The TERYT SIMC id of the locality.</param>
        /// <param name="ulic">The TERYT ULIC id of the street, or null for a locality without streets.</param>
        /// <param name="countyIds">The county parts the street was read under. They are copied.</param>
        /// <param name="addressPoints">The number of address points of the street.</param>
        /// <param name="buildings">The number of distinct buildings the address points are matched to.</param>
        /// <param name="count">The number of those buildings whose building data matches the filters.</param>
        /// <param name="items">The building rows asked for, or null when only the count was asked for. They are cloned.</param>
        public BuildingDataByStreetResult(
            string? streetName,
            string? localityName,
            string? simc,
            string? ulic,
            IEnumerable<int>? countyIds,
            int addressPoints,
            int buildings,
            long count,
            IEnumerable<BuildingDataByStreetItem>? items)
        {
            this.streetName = streetName;
            this.localityName = localityName;
            this.simc = simc;
            this.ulic = ulic;
            this.countyIds = countyIds is null ? null : [.. countyIds];
            this.addressPoints = addressPoints;
            this.buildings = buildings;
            this.count = count;
            this.items = Clone(items);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetResult"/> class by copying an existing instance.
        /// </summary>
        /// <param name="buildingDataByStreetResult">The source result to copy from.</param>
        public BuildingDataByStreetResult(BuildingDataByStreetResult? buildingDataByStreetResult)
            : base(buildingDataByStreetResult)
        {
            if (buildingDataByStreetResult != null)
            {
                streetName = buildingDataByStreetResult.streetName;
                localityName = buildingDataByStreetResult.localityName;
                simc = buildingDataByStreetResult.simc;
                ulic = buildingDataByStreetResult.ulic;
                countyIds = buildingDataByStreetResult.countyIds is null ? null : [.. buildingDataByStreetResult.countyIds];
                addressPoints = buildingDataByStreetResult.addressPoints;
                buildings = buildingDataByStreetResult.buildings;
                count = buildingDataByStreetResult.count;
                items = Clone(buildingDataByStreetResult.items);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetResult"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the result data.</param>
        public BuildingDataByStreetResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the street name, or null for a locality without streets.
        /// </summary>
        [JsonIgnore]
        public string? StreetName
        {
            get
            {
                return streetName;
            }
        }

        /// <summary>
        /// Gets the locality name.
        /// </summary>
        [JsonIgnore]
        public string? LocalityName
        {
            get
            {
                return localityName;
            }
        }

        /// <summary>
        /// Gets the TERYT SIMC id of the locality.
        /// </summary>
        [JsonIgnore]
        public string? SIMC
        {
            get
            {
                return simc;
            }
        }

        /// <summary>
        /// Gets the TERYT ULIC id of the street, or null for a locality without streets.
        /// </summary>
        [JsonIgnore]
        public string? ULIC
        {
            get
            {
                return ulic;
            }
        }

        /// <summary>
        /// Gets a copy of the county parts the street was read under.
        /// </summary>
        [JsonIgnore]
        public List<int>? CountyIds
        {
            get
            {
                return countyIds is null ? null : [.. countyIds];
            }
        }

        /// <summary>
        /// Gets the number of address points of the street, matched to a building or not.
        /// </summary>
        [JsonIgnore]
        public int AddressPoints
        {
            get
            {
                return addressPoints;
            }
        }

        /// <summary>
        /// Gets the number of distinct buildings the address points of the street are matched to.
        /// </summary>
        [JsonIgnore]
        public int Buildings
        {
            get
            {
                return buildings;
            }
        }

        /// <summary>
        /// Gets the number of buildings of the street whose building data matches the filters.
        /// </summary>
        [JsonIgnore]
        public long Count
        {
            get
            {
                return count;
            }
        }

        /// <summary>
        /// Gets clones of the building rows asked for, or null when only the count was asked for.
        /// </summary>
        [JsonIgnore]
        public List<BuildingDataByStreetItem>? Items
        {
            get
            {
                return Clone(items);
            }
        }

        private static List<BuildingDataByStreetItem>? Clone(IEnumerable<BuildingDataByStreetItem>? buildingDataByStreetItems)
        {
            if (buildingDataByStreetItems is null)
            {
                return null;
            }

            List<BuildingDataByStreetItem> result = [];
            foreach (BuildingDataByStreetItem buildingDataByStreetItem in buildingDataByStreetItems)
            {
                if (Core.Query.Clone(buildingDataByStreetItem) is BuildingDataByStreetItem buildingDataByStreetItem_Temp)
                {
                    result.Add(buildingDataByStreetItem_Temp);
                }
            }

            return result;
        }
    }
}
