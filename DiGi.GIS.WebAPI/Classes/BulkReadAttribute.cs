using System;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// Marks an action that reads data in bulk: one request can return the records of many objects or of a whole area (DiGi-Organization/DiGi.GIS.WebAPI#117). The marked routes are listed in <c>documentation/Bulk Read Routes.md</c>. The mark changes no response and refuses nothing.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class BulkReadAttribute : Attribute
    {
    }
}
