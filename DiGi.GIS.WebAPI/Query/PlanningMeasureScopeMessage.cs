using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.GIS.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Checks the scope shared by the planning measure reads (DiGi.GIS.WebAPI#109): the county parts, the aggregation level, the grid cell size and the minimum footprint area.
        /// <para>The county list must hold between one and <see cref="Constants.PlanningMeasure.MaximumCountyCount"/> identifiers, or <see cref="Constants.PlanningMeasure.MaximumFineGridCountyCount"/> for a grid of cells smaller than <see cref="Constants.PlanningMeasure.FineGridCellSize"/>. A grid cell read needs a cell size a run computes by default (<see cref="PostgreSQLOpenBuildingPlanningMeasureTaskOptions.CellSizes"/>) and the other levels take none, so a size that could not apply is never silently ignored.</para>
        /// </summary>
        /// <param name="countyIds">The county parts named by the caller.</param>
        /// <param name="unitType">The aggregation level named by the caller.</param>
        /// <param name="cellSize">The grid cell size in metres named by the caller.</param>
        /// <param name="minArea">The minimum footprint area in square metres named by the caller.</param>
        /// <returns>Why the scope is refused, or null when it is accepted.</returns>
        public static string? PlanningMeasureScopeMessage(IReadOnlyCollection<int>? countyIds, PlanningMeasureUnitType? unitType, int? cellSize, double minArea)
        {
            if (countyIds is null || countyIds.Count == 0)
            {
                return "At least one county must be named.";
            }

            if (countyIds.Count > Constants.PlanningMeasure.MaximumCountyCount)
            {
                return $"At most {Constants.PlanningMeasure.MaximumCountyCount} counties may be named.";
            }

            if (unitType is null || unitType.Value == PlanningMeasureUnitType.Undefined || !Enum.IsDefined(unitType.Value))
            {
                return "The unit type must be 1 (county part), 2 (municipality) or 3 (grid cell).";
            }

            if (unitType.Value == PlanningMeasureUnitType.GridCell)
            {
                HashSet<int> cellSizes = new PostgreSQLOpenBuildingPlanningMeasureTaskOptions().CellSizes ?? [];
                if (cellSize is null || !cellSizes.Contains(cellSize.Value))
                {
                    return $"A grid cell read needs one of the cell sizes {string.Join(", ", cellSizes)}.";
                }

                if (cellSize.Value < Constants.PlanningMeasure.FineGridCellSize && countyIds.Count > Constants.PlanningMeasure.MaximumFineGridCountyCount)
                {
                    return $"At most {Constants.PlanningMeasure.MaximumFineGridCountyCount} counties may be named for cells smaller than {Constants.PlanningMeasure.FineGridCellSize} m. Read the parts in several requests.";
                }
            }
            else if (cellSize is not null)
            {
                return "A cell size applies to grid cells only.";
            }

            if (!double.IsFinite(minArea) || minArea < 0)
            {
                return "The minimum area must be finite and not negative.";
            }

            return null;
        }
    }
}
