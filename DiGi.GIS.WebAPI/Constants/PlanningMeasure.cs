namespace DiGi.GIS.WebAPI.Constants
{
    /// <summary>
    /// Provides the limits applied to the planning measure reads served by the GIS PostgreSQL Web API (DiGi.GIS.WebAPI#109).
    /// </summary>
    public static class PlanningMeasure
    {
        /// <summary>
        /// The largest number of county parts one read may name, unless it asks for a fine grid (<see cref="MaximumFineGridCountyCount"/>).
        /// </summary>
        public static readonly int MaximumCountyCount = 100;

        /// <summary>
        /// The largest number of county parts one read of a fine grid may name: cells smaller than <see cref="FineGridCellSize"/>.
        /// <para>A grid read returns one row per occupied cell, so the response, not the database, is what has to fit the 100 s limit of the proxy and the memory of the server. Measured on a development machine for 40 000 cells of 100 m per county part: one part answers 29 MB in 2 s (65 MB as differences), four parts 114 MB in 6 s, so the 16 parts of the pilot area of paper 01 in one request would be about 0.5 GB (1 GB as differences).</para>
        /// </summary>
        public static readonly int MaximumFineGridCountyCount = 4;

        /// <summary>
        /// The cell size in metres below which a grid is fine and <see cref="MaximumFineGridCountyCount"/> applies.
        /// </summary>
        public static readonly int FineGridCellSize = 500;
    }
}
