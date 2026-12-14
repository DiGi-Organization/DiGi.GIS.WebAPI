using DiGi.Geometry.Planar.Classes;
using DiGi.Geometry.Planar.Interfaces;
using DiGi.GIS.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DiGi.GIS.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Builds the CSV rows of one test area's label export - one row per label row, every interpreter's rows included, in the columns of <see cref="Constants.OrtoArea.LabelCsvHeader"/> (header not included).
        /// <para>This is the server-side form of the Orto Data page's own export (DiGi.GIS.WebAPI.UI#84), column for column: a drawn object's row carries its polygon and sampled cell from <paramref name="ortoAreaObjects"/>; a footprint row carries the outline of the <paramref name="building2Ds"/> footprint with the same reference, and no cell. A row whose object or footprint is not found keeps its other columns with an empty <c>polygon_wkt</c>.</para>
        /// <para>Every number is written invariantly (shortest round-trip form), a date as the JSON wire writes it, and a cell holding a comma, a quote or a line break is quoted with its quotes doubled (RFC 4180), so the file reads the same under any culture.</para>
        /// </summary>
        /// <param name="ortoArea">The test area the rows belong to; its key and bounding box fill the first two columns.</param>
        /// <param name="ortoAreaLabels">The label rows of the area, all interpreters.</param>
        /// <param name="ortoAreaObjects">The polygons drawn in the area, or null when none could be read.</param>
        /// <param name="building2Ds">The stored footprints of the area's bounding box, or null when none could be read.</param>
        /// <returns>The CSV rows in label order, without line ends; an empty list when the area is null or holds no label.</returns>
        public static List<string> OrtoAreaLabelCsvRows(OrtoArea? ortoArea, IEnumerable<OrtoAreaLabel>? ortoAreaLabels, IEnumerable<OrtoAreaObject>? ortoAreaObjects, IEnumerable<Building2D>? building2Ds)
        {
            List<string> result = [];
            if (ortoArea is null || ortoAreaLabels is null)
            {
                return result;
            }

            static string Number(double value)
            {
                return double.IsFinite(value) ? value.ToString("R", CultureInfo.InvariantCulture) : string.Empty;
            }

            static string Cell(string? value)
            {
                if (string.IsNullOrEmpty(value))
                {
                    return string.Empty;
                }

                if (value.IndexOfAny([',', '"', '\r', '\n']) < 0)
                {
                    return value;
                }

                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            static string Wire<T>(T value)
            {
                // The JSON writer's own spelling of the value, without the quotes - what the page's export copied from the label
                // read once the browser had parsed it. The relaxed encoder keeps a '+' offset as '+', not as the default's \u002B.
                using MemoryStream memoryStream = new();
                using (Utf8JsonWriter utf8JsonWriter = new(memoryStream, new JsonWriterOptions() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
                {
                    JsonSerializer.Serialize(utf8JsonWriter, value);
                }

                return Encoding.UTF8.GetString(memoryStream.ToArray()).Trim('"');
            }

            static string Wkt(List<Point2D>? point2Ds)
            {
                if (point2Ds is null || point2Ds.Count < 3)
                {
                    return string.Empty;
                }

                List<string> coordinates = [];
                foreach (Point2D point2D in point2Ds)
                {
                    coordinates.Add(Number(point2D.X) + " " + Number(point2D.Y));
                }

                coordinates.Add(Number(point2Ds[0].X) + " " + Number(point2Ds[0].Y));
                return "POLYGON((" + string.Join(",", coordinates) + "))";
            }

            Dictionary<string, OrtoAreaObject> ortoAreaObjects_ByObjectId = new(StringComparer.Ordinal);
            if (ortoAreaObjects is not null)
            {
                foreach (OrtoAreaObject ortoAreaObject in ortoAreaObjects)
                {
                    if (ortoAreaObject is not null && !string.IsNullOrEmpty(ortoAreaObject.ObjectId))
                    {
                        ortoAreaObjects_ByObjectId.TryAdd(ortoAreaObject.ObjectId, ortoAreaObject);
                    }
                }
            }

            Dictionary<string, Building2D> building2Ds_ByReference = new(StringComparer.Ordinal);
            if (building2Ds is not null)
            {
                foreach (Building2D building2D in building2Ds)
                {
                    if (building2D?.Reference is string reference && !string.IsNullOrEmpty(reference))
                    {
                        building2Ds_ByReference.TryAdd(reference, building2D);
                    }
                }
            }

            BoundingBox2D? boundingBox2D = ortoArea.BoundingBox2D;
            string bbox = boundingBox2D is null ? string.Empty : string.Join(",", Number(boundingBox2D.Min.X), Number(boundingBox2D.Min.Y), Number(boundingBox2D.Max.X), Number(boundingBox2D.Max.Y));

            foreach (OrtoAreaLabel ortoAreaLabel in ortoAreaLabels)
            {
                if (ortoAreaLabel is null)
                {
                    continue;
                }

                bool isDrawn = !string.IsNullOrEmpty(ortoAreaLabel.ObjectId);

                string cellId = string.Empty;
                string polygonWkt = string.Empty;
                if (isDrawn)
                {
                    if (ortoAreaObjects_ByObjectId.TryGetValue(ortoAreaLabel.ObjectId!, out OrtoAreaObject? ortoAreaObject))
                    {
                        cellId = ortoAreaObject.CellIndex is int cellIndex ? cellIndex.ToString(CultureInfo.InvariantCulture) : string.Empty;
                        polygonWkt = Wkt(ortoAreaObject.Polygon2D?.GetPoints());
                    }
                }
                else if (ortoAreaLabel.Reference is string reference && building2Ds_ByReference.TryGetValue(reference, out Building2D? building2D))
                {
                    polygonWkt = Wkt((building2D.ToDiGi()?.PolygonalFace2D?.ExternalEdge as ISegmentable2D)?.GetPoints());
                }

                string[] cells =
                [
                    Cell(ortoArea.AreaKey),
                    Cell(bbox),
                    Cell(cellId),
                    isDrawn ? "drawn" : "footprint",
                    ortoAreaLabel.CountyId is int countyId ? countyId.ToString(CultureInfo.InvariantCulture) : string.Empty,
                    Cell(ortoAreaLabel.Reference),
                    isDrawn ? Cell(ortoAreaLabel.ObjectId) : string.Empty,
                    Cell(polygonWkt),
                    ortoAreaLabel.EpochYear.ToString(CultureInfo.InvariantCulture),
                    ortoAreaLabel.ObservationDateMin is DateOnly observationDateMin ? Wire(observationDateMin) : string.Empty,
                    ortoAreaLabel.ObservationDateMax is DateOnly observationDateMax ? Wire(observationDateMax) : string.Empty,
                    ortoAreaLabel.State.ToString(CultureInfo.InvariantCulture),
                    Cell(ortoAreaLabel.Interpreter),
                    Cell(ortoAreaLabel.Note),
                    Cell(Wire(ortoAreaLabel.UpdatedAt))
                ];

                result.Add(string.Join(",", cells));
            }

            return result;
        }
    }
}
