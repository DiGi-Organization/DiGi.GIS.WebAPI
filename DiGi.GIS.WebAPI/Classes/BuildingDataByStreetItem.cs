using DiGi.Core.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// One building of a <see cref="BuildingDataByStreetResult"/>: its reference, the house numbers of the street that point at it, and its projected building data.
    /// <para>Compact on purpose: unlike <see cref="BuildingDataByAddressItem"/> it carries no address point objects (location, postal code, PRG ids), so a whole street fits in one answer.</para>
    /// </summary>
    public class BuildingDataByStreetItem : SerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Reference))]
        private readonly string? reference;

        [JsonInclude, JsonPropertyName(nameof(HouseNumbers))]
        private readonly List<string>? houseNumbers;

        // Held as SerializableObjectWrapper for the reason BuildingDataByAddressItem gives: a JsonObject member reads back empty.
        [JsonInclude, JsonPropertyName(nameof(BuildingData))]
        private readonly SerializableObjectWrapper? buildingData;

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetItem"/> class.
        /// </summary>
        /// <param name="reference">The <c>building_2d</c> reference of the building.</param>
        /// <param name="houseNumbers">The house numbers of the street matched to the building, in house number order. They are copied.</param>
        /// <param name="buildingData">The projected building data, keyed by stored column unique id, or null when there is none.</param>
        public BuildingDataByStreetItem(string? reference, IEnumerable<string>? houseNumbers, JsonObject? buildingData)
        {
            this.reference = reference;
            this.houseNumbers = houseNumbers is null ? null : [.. houseNumbers];
            this.buildingData = buildingData is null ? null : new SerializableObjectWrapper(buildingData);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetItem"/> class by copying an existing instance.
        /// </summary>
        /// <param name="buildingDataByStreetItem">The source item to copy from.</param>
        public BuildingDataByStreetItem(BuildingDataByStreetItem? buildingDataByStreetItem)
            : base(buildingDataByStreetItem)
        {
            if (buildingDataByStreetItem != null)
            {
                reference = buildingDataByStreetItem.reference;
                houseNumbers = buildingDataByStreetItem.houseNumbers is null ? null : [.. buildingDataByStreetItem.houseNumbers];
                buildingData = buildingDataByStreetItem.buildingData is null ? null : new SerializableObjectWrapper(buildingDataByStreetItem.buildingData);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetItem"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing the item data.</param>
        public BuildingDataByStreetItem(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the <c>building_2d</c> reference of the building.
        /// </summary>
        [JsonIgnore]
        public string? Reference
        {
            get
            {
                return reference;
            }
        }

        /// <summary>
        /// Gets a copy of the house numbers of the street matched to the building, in house number order.
        /// </summary>
        [JsonIgnore]
        public List<string>? HouseNumbers
        {
            get
            {
                return houseNumbers is null ? null : [.. houseNumbers];
            }
        }

        /// <summary>
        /// Gets a deep copy of the projected building data, keyed by stored column unique id, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public JsonObject? BuildingData
        {
            get
            {
                return buildingData?.ToJsonObject();
            }
        }
    }
}
