using DiGi.PostgreSQL.Table.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// Parameter of <c>POST gis/buildingdata/bystreet</c>: the street to read, the optional filters its buildings must match, and the optional rows to return.
    /// <para>The street is named either by <see cref="Text"/> - a free-text street name resolved through the address search to the street of its best match - or by the TERYT pair <see cref="SIMC"/> and <see cref="ULIC"/> together with <see cref="CountyId"/>. <see cref="SIMC"/> wins when both are sent.</para>
    /// </summary>
    public class BuildingDataByStreetParameter : DiGi.WebAPI.Classes.Parameter
    {
        /// <summary>
        /// Gets or sets the street name to resolve, as typed (typos, missing diacritics and partial names are tolerated); ignored when <see cref="SIMC"/> is sent.
        /// <para>The street of the best-ranked address point is taken - its locality and street ids - so send <see cref="CountyId"/> as well when the name is common: <c>Korfantego</c> alone may resolve to a street in another town. The answer names the street it resolved to.</para>
        /// </summary>
        /// <example>Wojciecha Korfantego</example>
        public string? Text { get; set; }

        /// <summary>
        /// Gets or sets the county part that narrows the street resolution; required with <see cref="SIMC"/>.
        /// <para>The street is then read under every polygon part of that county, because an address point is filed under the part it lies in.</para>
        /// </summary>
        /// <example>55417</example>
        public int? CountyId { get; set; }

        /// <summary>
        /// Gets or sets the TERYT SIMC id of the locality, as the address points carry it (leading zeros are significant), or null to resolve <see cref="Text"/>.
        /// </summary>
        /// <example>0918123</example>
        public string? SIMC { get; set; }

        /// <summary>
        /// Gets or sets the TERYT ULIC id of the street within <see cref="SIMC"/>, or null for a locality without streets. Ignored without <see cref="SIMC"/>.
        /// </summary>
        /// <example>09357</example>
        public string? ULIC { get; set; }

        /// <summary>
        /// Gets or sets the optional filters the buildings of the street must match, in the body shape of <c>countbyfiltergroup</c>; null counts every building of the street that has a building data row.
        /// </summary>
        public FilterGroup? FilterGroup { get; set; }

        /// <summary>
        /// Gets or sets the columns projected into each returned row; null projects the default columns of <c>byaddress</c>. <c>reference</c> is always included. Ignored when no rows are asked for.
        /// </summary>
        public List<string>? ColumnUniqueIds { get; set; }

        /// <summary>
        /// Gets or sets the optional sort order of the returned rows, applied in list order (<c>NULLS LAST</c>, ties broken by <c>reference</c>). Ignored when no rows are asked for.
        /// </summary>
        public List<SortCondition>? SortConditions { get; set; }

        /// <summary>
        /// Gets or sets the number of building rows to return besides the count: null or 0 answers the count only, 1 to 1000 returns that many rows; outside that range the request is refused with 400, never clamped.
        /// </summary>
        /// <example>0</example>
        public int? Limit { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetParameter"/> class.
        /// </summary>
        public BuildingDataByStreetParameter()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetParameter"/> class by copying another instance.
        /// <para>The filter group is shared, not cloned: <see cref="DiGi.PostgreSQL.Table.Classes.FilterGroup"/> is not a serializable object. The lists are copied into new lists, the sort conditions shared.</para>
        /// </summary>
        /// <param name="buildingDataByStreetParameter">The instance to copy; null leaves every member at its default.</param>
        public BuildingDataByStreetParameter(BuildingDataByStreetParameter buildingDataByStreetParameter)
            : base(buildingDataByStreetParameter)
        {
            if (buildingDataByStreetParameter is not null)
            {
                Text = buildingDataByStreetParameter.Text;
                CountyId = buildingDataByStreetParameter.CountyId;
                SIMC = buildingDataByStreetParameter.SIMC;
                ULIC = buildingDataByStreetParameter.ULIC;
                FilterGroup = buildingDataByStreetParameter.FilterGroup;
                ColumnUniqueIds = buildingDataByStreetParameter.ColumnUniqueIds is null ? null : [.. buildingDataByStreetParameter.ColumnUniqueIds];
                SortConditions = buildingDataByStreetParameter.SortConditions is null ? null : [.. buildingDataByStreetParameter.SortConditions];
                Limit = buildingDataByStreetParameter.Limit;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BuildingDataByStreetParameter"/> class using a <see cref="JsonObject"/>.
        /// </summary>
        /// <param name="jsonObject">The JSON object containing data used to initialize the parameter.</param>
        public BuildingDataByStreetParameter(JsonObject jsonObject)
            : base(jsonObject)
        {
        }
    }
}
