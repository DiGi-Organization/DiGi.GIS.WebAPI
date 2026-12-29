#### [DiGi\.GIS\.WebAPI](DiGi.GIS.WebAPI.Overview.md 'DiGi\.GIS\.WebAPI\.Overview')

## DiGi\.GIS\.WebAPI\.Constants Namespace
### Classes

<a name='DiGi.GIS.WebAPI.Constants.Building2D'></a>

## Building2D Class

Provides the limits applied to building 2D queries served by the GIS PostgreSQL Web API\.

```csharp
public static class Building2D
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Building2D
### Fields

<a name='DiGi.GIS.WebAPI.Constants.Building2D.MaximumEstimatedCountCountyCount'></a>

## Building2D\.MaximumEstimatedCountCountyCount Field

The largest number of county parts a single estimated count request may name\.

An estimate is read from the catalogue rather than the table, so the whole country - 406 county parts - costs one query and is well inside the cap. The cap only stops a request from naming an unbounded list.

```csharp
public static readonly int MaximumEstimatedCountCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.Building2D.MaximumGeometrySourceCountCountyCount'></a>

## Building2D\.MaximumGeometrySourceCountCountyCount Field

The largest number of county parts a single geometry source count request may name\.

Unlike an estimate, the count reads every row of each part named, so the whole country is read in several requests.

```csharp
public static readonly int MaximumGeometrySourceCountCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData'></a>

## BuildingData Class

Provides the limits applied to building data queries served by the GIS PostgreSQL Web API\.

```csharp
public static class BuildingData
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BuildingData
### Fields

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.ByAddressDefaultColumnUniqueIds'></a>

## BuildingData\.ByAddressDefaultColumnUniqueIds Field

The projection `byaddress` reads with when the caller sends no `columns`\.

Chosen for one question - what the building is, how big it is, when it was built, where it stands - and small enough that a handful of matches stays a few kilobytes instead of the 93 809 bytes an unprojected `tablebyreference` answered for one building (measured 2026-11-16; DiGi-Organization/DiGi.GIS.WebAPI#85). Every id was checked against the 246-column catalogue on that date. A default column the stored table no longer holds is dropped with a warning when read, never refused.

```csharp
public static readonly List<string> ByAddressDefaultColumnUniqueIds;
```

#### Field Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.ByAddressLimit_Maximum'></a>

## BuildingData\.ByAddressLimit\_Maximum Field

The largest number of address matches `byaddress` answers in one request\.

The ceiling of 100 matches the one `addresspoint/buildingsbyaddress` accepts, because byaddress ranks and caps its matches the same way; each match costs one row of building data read (DiGi-Organization/DiGi.GIS.WebAPI#85).

```csharp
public const int ByAddressLimit_Maximum = 100;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.ByAddressLimit_Minimum'></a>

## BuildingData\.ByAddressLimit\_Minimum Field

The smallest accepted value of `limit` on an address search or on `byaddress`\.

A [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') limit is refused by both endpoints; a set limit outside the bounds of [ByAddressLimit\_Maximum](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.BuildingData.ByAddressLimit_Maximum 'DiGi\.GIS\.WebAPI\.Constants\.BuildingData\.ByAddressLimit\_Maximum') is refused with 400, never clamped. The two endpoints share this pair so a caller cannot pick one county answer set on `buildingsbyaddress` and a different one on `byaddress` (DiGi-Organization/DiGi.GIS.WebAPI#85).

```csharp
public const int ByAddressLimit_Minimum = 1;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.MaximumAdministrativeAreal2DCountyCount'></a>

## BuildingData\.MaximumAdministrativeAreal2DCountyCount Field

The largest number of distinct counties one area count may iterate\.

An area above the subdivision level is counted one county partition at a time, sequentially, so the cost follows the counties its subdivisions sit in. The ceiling of 500 allows a whole-country count across all 406 county parts, while protecting the database connection pool against unbounded input.

```csharp
public static readonly int MaximumAdministrativeAreal2DCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.MaximumAdministrativeAreal2DReferenceCount'></a>

## BuildingData\.MaximumAdministrativeAreal2DReferenceCount Field

The largest number of building references a Subdivision's polygon may resolve to when a building data read is confined to that Subdivision\.

The references travel into one `reference = ANY(@array)` parameter per county partition and are built server-side, so this is not the 10 000 cap on client-supplied references; Bemowo (55413) resolves to 6 435 (measured 2026-11-16). The ceiling of 200 000 bounds the statement against a pathological polygon (DiGi-Organization/DiGi.GIS.WebAPI#83).

```csharp
public static readonly int MaximumAdministrativeAreal2DReferenceCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.MaximumAggregateSummariesMeasureCount'></a>

## BuildingData\.MaximumAggregateSummariesMeasureCount Field

The largest number of single\-value aggregate measures one `aggregatesummary/batch` request may carry\.

The measures share one filter, one connection and one SQL command, so the cost follows the measure count. The ceiling of 100 is a guardrail against pathological requests - far above any realistic client - and stays at the converter's own cap so the 400 pre-check and the converter's refusal agree (DiGi-Organization/DiGi.GIS.WebAPI#56).

```csharp
public static readonly int MaximumAggregateSummariesMeasureCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.MaximumLimit'></a>

## BuildingData\.MaximumLimit Field

The largest accepted value of `BuildingDataByFilterGroupParameter.Limit` on a filter\-group table read\.

The ceiling bounds the rows one request may return and the sort work behind them; it is far above any realistic top-N question (DiGi-Organization/DiGi.GIS.WebAPI#84).

```csharp
public static readonly int MaximumLimit;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.MaximumStreetAddressPointCount'></a>

## BuildingData\.MaximumStreetAddressPointCount Field

The largest number of address points one street of `bystreet` may hold\.

A street is read in one statement and its buildings travel into one `reference = ANY(@array)` parameter per county part. A city street holds tens to a few hundred points (ul. Wojciecha Korfantego, Warszawa: 88); the ceiling bounds the statement against a pathological locality without streets, and a street beyond it answers 400 rather than a partial count.

```csharp
public static readonly int MaximumStreetAddressPointCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingData.MinimumLimit'></a>

## BuildingData\.MinimumLimit Field

The smallest accepted value of `BuildingDataByFilterGroupParameter.Limit` on a filter\-group table read\.

A [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') limit reads every matching row; a set limit outside these bounds is refused with 400 before any connection is opened - refused, never clamped (DiGi-Organization/DiGi.GIS.WebAPI#84).

```csharp
public static readonly int MinimumLimit;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingModel'></a>

## BuildingModel Class

Provides the limits applied to building model queries served by the GIS PostgreSQL Web API\.

```csharp
public static class BuildingModel
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → BuildingModel
### Fields

<a name='DiGi.GIS.WebAPI.Constants.BuildingModel.DefaultItemsByCountyIdLimit'></a>

## BuildingModel\.DefaultItemsByCountyIdLimit Field

The default number of building models one page of `gis/buildingmodel/itemsbycountyid` holds \- the batch size of the server\-side solar solve\.

```csharp
public const int DefaultItemsByCountyIdLimit = 100;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.BuildingModel.MaximumItemsByCountyIdLimit'></a>

## BuildingModel\.MaximumItemsByCountyIdLimit Field

The largest number of building models one page of `gis/buildingmodel/itemsbycountyid` may hold\.

Every model travels with its full geometry, so a page is bounded to keep one response, and the server's copies of it, within a few tens of megabytes. A client walking a county part asks for more pages, not larger ones.

```csharp
public const int MaximumItemsByCountyIdLimit = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.Compression'></a>

## Compression Class

Provides the compression settings applied to request payloads sent to the GIS PostgreSQL Web API\.

```csharp
public static class Compression
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Compression
### Fields

<a name='DiGi.GIS.WebAPI.Constants.Compression.Level'></a>

## Compression\.Level Field

The GZip compression level used for request payloads\.

[System\.IO\.Compression\.CompressionLevel\.Fastest](https://learn.microsoft.com/en-us/dotnet/api/system.io.compression.compressionlevel.fastest 'System\.IO\.Compression\.CompressionLevel\.Fastest') rather than [System\.IO\.Compression\.CompressionLevel\.Optimal](https://learn.microsoft.com/en-us/dotnet/api/system.io.compression.compressionlevel.optimal 'System\.IO\.Compression\.CompressionLevel\.Optimal'): on the bulk import path the client is CPU bound, and compressing a multi-megabyte JSON batch at [System\.IO\.Compression\.CompressionLevel\.Optimal](https://learn.microsoft.com/en-us/dotnet/api/system.io.compression.compressionlevel.optimal 'System\.IO\.Compression\.CompressionLevel\.Optimal') costs several times more than it saves in transfer. Revisit if the link to the host becomes the bottleneck.

```csharp
public static readonly CompressionLevel Level;
```

#### Field Value
[System\.IO\.Compression\.CompressionLevel](https://learn.microsoft.com/en-us/dotnet/api/system.io.compression.compressionlevel 'System\.IO\.Compression\.CompressionLevel')

<a name='DiGi.GIS.WebAPI.Constants.FileName'></a>

## FileName Class

Provides constant values for file names used within the GIS PostgreSQL Web API\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.GIS.WebAPI.Constants.FileName.GISWebAPIConfigurationFile'></a>

## FileName\.GISWebAPIConfigurationFile Field

Gets the filename of the configuration file for the GIS PostgreSQL Web API\.

```csharp
public const string GISWebAPIConfigurationFile = "GIS_WebAPI.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.Header'></a>

## Header Class

Provides the names of the HTTP headers the GIS Web API sets on its responses\.

```csharp
public static class Header
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Header
### Fields

<a name='DiGi.GIS.WebAPI.Constants.Header.EPWFileId'></a>

## Header\.EPWFileId Field

The response header of `gis/epwfile/item` carrying the id of the `epw_file` row whose file the body holds, as an invariant integer\. A client stores it as the weather source id of a solar radiation summary; the body is unchanged\.

```csharp
public const string EPWFileId = "DiGi-EPWFile-Id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.Header.Key'></a>

## Header\.Key Field

The request header carrying an access key\.

```csharp
public const string Key = "key";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.Header.NextCursor'></a>

## Header\.NextCursor Field

The response header carrying the cursor of the next page of a physical\-order building data read\. Absent when the county part is exhausted, and absent when the endpoint answered in reference order instead\.

`gis/buildingmodel/itemsbycountyid` answers it too, as the invariant row id to pass as the next `idafter`, present whenever the page is full.

```csharp
public const string NextCursor = "DiGi-Next-Cursor";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.Name'></a>

## Name Class

Provides a collection of constant name identifiers used within the GIS PostgreSQL Web API\.

```csharp
public static class Name
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Name

<a name='DiGi.GIS.WebAPI.Constants.Name.Client'></a>

## Name\.Client Class

Provides the identifiers for the named HTTP clients created by the Web API\.

```csharp
public static class Name.Client
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Client
### Fields

<a name='DiGi.GIS.WebAPI.Constants.Name.Client.Geoportal'></a>

## Name\.Client\.Geoportal Field

The Geoportal client identifier\.

```csharp
public static readonly string Geoportal;
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.Name.Client.GIS'></a>

## Name\.Client\.GIS Field

The GIS client identifier\.

```csharp
public static readonly string GIS;
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.Name.Client.GUGiK'></a>

## Name\.Client\.GUGiK Field

The GUGiK \(Główny Urząd Geodezji i Kartografii\) client identifier\.

```csharp
public static readonly string GUGiK;
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea'></a>

## OrtoArea Class

Provides the defaults of the full\-interpretation test areas served by the GIS PostgreSQL Web API \(`gis/ortoarea`\)\.

Every value here is protocol-tunable: the wire contract names them as defaults rather than fixed limits, so a host may retune them by changing this file - the routes, parameter names and status contract stay the same.

```csharp
public static class OrtoArea
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OrtoArea
### Fields

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.CellCountMaximum'></a>

## OrtoArea\.CellCountMaximum Field

The largest number of sampled cells a new area draws\.

```csharp
public const int CellCountMaximum = 50;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.CellCountMinimum'></a>

## OrtoArea\.CellCountMinimum Field

The smallest number of sampled cells a new area draws, when the grid holds that many\.

```csharp
public const int CellCountMinimum = 5;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.CellSize'></a>

## OrtoArea\.CellSize Field

The edge length of one sampling\-grid cell, in metres\.

The grid is aligned to multiples of this value over the area box (the floor/ceiling index idiom of [DiGi\.GIS\.Create\.OrtoAvailabilityMatrix\(System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\},System\.Double,System\.Double,System\.Nullable\{System\.DateTimeOffset\}\)](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.create.ortoavailabilitymatrix#digi-gis-create-ortoavailabilitymatrix(system-collections-generic-ienumerable{digi-gis-classes-ortosheet}-system-double-system-double-system-nullable{system-datetimeoffset}) 'DiGi\.GIS\.Create\.OrtoAvailabilityMatrix\(System\.Collections\.Generic\.IEnumerable\{DiGi\.GIS\.Classes\.OrtoSheet\},System\.Double,System\.Double,System\.Nullable\{System\.DateTimeOffset\}\)')), so the same box always yields the same grid.

```csharp
public const double CellSize = 100;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.ImageBlankRefetchCount'></a>

## OrtoArea\.ImageBlankRefetchCount Field

The number of times the WMS is asked again, after [ImageBlankRefetchDelay](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.OrtoArea.ImageBlankRefetchDelay 'DiGi\.GIS\.WebAPI\.Constants\.OrtoArea\.ImageBlankRefetchDelay'), when it answers a blank \(uniform\) tile \(DiGi\.GIS\.WebAPI\#76\)\.

Blanks are flaky and independent: on 2026-11-05, 6 of 20 identical requests for a covered square in central Warsaw (`TIME=2024`) came back blank, in no run longer than two. Three refetches leave about 0.3^4 ≈ 1 % of first loads blank; one that stays blank is not stored and answers 503, so the next request tries again.

```csharp
public const int ImageBlankRefetchCount = 3;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.ImageBlankRefetchDelay'></a>

## OrtoArea\.ImageBlankRefetchDelay Field

The delay before each blank refetch \([ImageBlankRefetchCount](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.OrtoArea.ImageBlankRefetchCount 'DiGi\.GIS\.WebAPI\.Constants\.OrtoArea\.ImageBlankRefetchCount')\)\. Short, because a blank is an answer, not a transport failure that needs back\-off\.

```csharp
public static readonly TimeSpan ImageBlankRefetchDelay;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.ImageFetchRetryCount'></a>

## OrtoArea\.ImageFetchRetryCount Field

The number of times a failed WMS fetch is retried before the request answers 503\.

A fetch that still fails is a transport failure (image status 2): it is never stored, so the next request tries again.

```csharp
public const int ImageFetchRetryCount = 2;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.ImageFetchRetryDelay'></a>

## OrtoArea\.ImageFetchRetryDelay Field

The delay before the first WMS fetch retry, doubling after each attempt\.

```csharp
public static readonly TimeSpan ImageFetchRetryDelay;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.LabelCsvContentType'></a>

## OrtoArea\.LabelCsvContentType Field

The media type of the label export: CSV in UTF\-8 \(RFC 4180, CRLF line ends\)\.

```csharp
public const string LabelCsvContentType = "text/csv; charset=utf-8";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.LabelCsvHeader'></a>

## OrtoArea\.LabelCsvHeader Field

The header row of the label export \(`gis/ortoarea/labelsexport`\): the fixed columns of the agreement \(kappa\) input of DiGi\.GIS\.WebAPI\.UI\#84, in the order the Orto Data page has always written them\.

The column names are a contract with every reader of an exported file - the page's own download, a script and an AI model alike - so a column is only ever appended, never renamed or reordered.

```csharp
public const string LabelCsvHeader = "area_key,bbox,cell_id,object_kind,county_id,reference,object_id,polygon_wkt,epoch_year,observation_date_min,observation_date_max,state,interpreter,note,updated_at";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.MaximumAreaSide'></a>

## OrtoArea\.MaximumAreaSide Field

The largest side of a test area bounding box, in metres, applied to every `gis/ortoarea` route\.

Two things are sized by it. The WMS tile fetched per area and epoch is scaled against this side so the tile stays inside the orthophoto services' scale limit ([DiGi\.GIS\.Constants\.WebService\.OrtoMaxScaleDenominator](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.constants.webservice.ortomaxscaledenominator 'DiGi\.GIS\.Constants\.WebService\.OrtoMaxScaleDenominator')) whatever shape the box has; and the `orto_sheet` reads behind the epoch list and the label observation dates fan out over the box, so an unbounded box would turn one request into a whole-index scan. A box wider than this answers 400.

```csharp
public const double MaximumAreaSide = 2000;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.MaximumImagePixelSize'></a>

## OrtoArea\.MaximumImagePixelSize Field

The tile width and height cap, in pixels, of an area image\.

The width is `clamp(ceil(box.Width × MaximumImagePixelSize ÷ MaximumAreaSide), MinimumImagePixelSize, MaximumImagePixelSize)`, which fixes the ground scale of the fetch near one metre per pixel whatever the box, and the height follows the box aspect ratio capped at this value.

```csharp
public const int MaximumImagePixelSize = 2048;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.MinimumImagePixelSize'></a>

## OrtoArea\.MinimumImagePixelSize Field

The smallest tile width, in pixels, an area image is fetched at\.

The services answer requests below a certain size poorly, and the floor keeps the scale of a very small box predictable; the scale is then verified against [DiGi\.GIS\.Constants\.WebService\.OrtoMaxScaleDenominator](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.constants.webservice.ortomaxscaledenominator 'DiGi\.GIS\.Constants\.WebService\.OrtoMaxScaleDenominator') before the fetch.

```csharp
public const int MinimumImagePixelSize = 64;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoArea.SamplingFraction'></a>

## OrtoArea\.SamplingFraction Field

The fraction of the grid cells drawn as the sampled cells of a new area\.

The effective count is `clamp(round(total cells × SamplingFraction), CellCountMinimum, CellCountMaximum)` and never exceeds the total - a tiny grid samples every cell it has.

```csharp
public const double SamplingFraction = 0.2;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.WebAPI.Constants.OrtoDatas'></a>

## OrtoDatas Class

Provides the limits applied to orthophoto queries served by the GIS PostgreSQL Web API\.

```csharp
public static class OrtoDatas
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → OrtoDatas
### Fields

<a name='DiGi.GIS.WebAPI.Constants.OrtoDatas.MaximumCoverageCountyCount'></a>

## OrtoDatas\.MaximumCoverageCountyCount Field

The largest number of distinct counties one coverage request may have measured exactly\.

A subdivision or a municipality has no partition of its own, so its coverage is counted rather than estimated - one read per side of the county it sits in, measured at 0.10 s for a county of 33 000 buildings and 0.63 s for the largest in the country. Every subdivision and municipality of one county is served from that single pass, so the cost follows the counties named and not the identifiers.

The ceiling of 500 allows full-country listings covering all 380 Polish counties at once, while protecting the database connection pool against unbounded input.

```csharp
public static readonly int MaximumCoverageCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoDatas.MaximumSampleCount'></a>

## OrtoDatas\.MaximumSampleCount Field

The largest number of references a subdivision comparison may name back per category\.

The comparison itself walks a whole county, and the counts it returns are exact whatever this is set to. The samples exist to make a disagreement actionable without returning a hundred thousand strings, so the ceiling bounds the response rather than the work.

`const` rather than `static readonly` so `subdivisionlinksbycountyid` can carry it as the maximum of a [System\.ComponentModel\.DataAnnotations\.RangeAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.rangeattribute 'System\.ComponentModel\.DataAnnotations\.RangeAttribute'), whose argument has to be a compile-time constant (DiGi-Organization/DiGi.GIS.WebAPI#47).

```csharp
public const int MaximumSampleCount = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.OrtoDatas.MaximumSummaryCountyCount'></a>

## OrtoDatas\.MaximumSummaryCountyCount Field

The largest number of counties a summary or queue request may name at once\.

Each county costs a grouped aggregate over one partition, which is cheap, but the request is unauthenticated and naming every county in the country in one call is not what these are for. Omitting the identifiers entirely is still allowed and answers every partition in a single grouped statement, which is one query rather than many.

```csharp
public static readonly int MaximumSummaryCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.PlanningMeasure'></a>

## PlanningMeasure Class

Provides the limits applied to the planning measure reads served by the GIS PostgreSQL Web API \(DiGi\.GIS\.WebAPI\#109\)\.

```csharp
public static class PlanningMeasure
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → PlanningMeasure
### Fields

<a name='DiGi.GIS.WebAPI.Constants.PlanningMeasure.FineGridCellSize'></a>

## PlanningMeasure\.FineGridCellSize Field

The cell size in metres below which a grid is fine and [MaximumFineGridCountyCount](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.PlanningMeasure.MaximumFineGridCountyCount 'DiGi\.GIS\.WebAPI\.Constants\.PlanningMeasure\.MaximumFineGridCountyCount') applies\.

```csharp
public static readonly int FineGridCellSize;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.PlanningMeasure.MaximumCountyCount'></a>

## PlanningMeasure\.MaximumCountyCount Field

The largest number of county parts one read may name, unless it asks for a fine grid \([MaximumFineGridCountyCount](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.PlanningMeasure.MaximumFineGridCountyCount 'DiGi\.GIS\.WebAPI\.Constants\.PlanningMeasure\.MaximumFineGridCountyCount')\)\.

```csharp
public static readonly int MaximumCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.PlanningMeasure.MaximumFineGridCountyCount'></a>

## PlanningMeasure\.MaximumFineGridCountyCount Field

The largest number of county parts one read of a fine grid may name: cells smaller than [FineGridCellSize](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.PlanningMeasure.FineGridCellSize 'DiGi\.GIS\.WebAPI\.Constants\.PlanningMeasure\.FineGridCellSize')\.

A grid read returns one row per occupied cell, so the response, not the database, is what has to fit the 100 s limit of the proxy and the memory of the server. Measured on a development machine for 40 000 cells of 100 m per county part: one part answers 29 MB in 2 s (65 MB as differences), four parts 114 MB in 6 s, so the 16 parts of the pilot area of paper 01 in one request would be about 0.5 GB (1 GB as differences).

```csharp
public static readonly int MaximumFineGridCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.SolarRadiation'></a>

## SolarRadiation Class

Provides the constants of the stored solar radiation endpoints\.

```csharp
public static class SolarRadiation
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SolarRadiation
### Fields

<a name='DiGi.GIS.WebAPI.Constants.SolarRadiation.HourCount'></a>

## SolarRadiation\.HourCount Field

The number of hours of the solar reference year, and so the length of every surface's shading factors a stored result must carry: 365 days of 24 hours, 29 February excluded\.

```csharp
public const int HourCount = 8760;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.SolarRadiation.MaximumBatchCount'></a>

## SolarRadiation\.MaximumBatchCount Field

The largest number of results one request to `gis/buildingsolarradiation/setsolarradiations` may carry\.

Every result of a county part goes into one upsert of 13 parameters per result, and Npgsql allows 65 535 parameters per statement, so a part could take 5 041; the cap stays well under that. A client splits a larger batch by memory first (`SerializableObjectsPostOptions.BatchMemorySize`), which at 8 760 bytes of factors per surface keeps a request far below it in practice.

```csharp
public const int MaximumBatchCount = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.Terrain'></a>

## Terrain Class

Provides the limits applied to terrain queries served by the GIS PostgreSQL Web API\.

```csharp
public static class Terrain
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Terrain
### Fields

<a name='DiGi.GIS.WebAPI.Constants.Terrain.EdgeLengthFactor'></a>

## Terrain\.EdgeLengthFactor Field

How many times its own vertex spacing a terrain mesh triangle's longest edge may reach before it is treated as bridging no data\.

A Delaunay triangulation covers the convex hull of its sites, so without a limit the mesh bridges county edges, no-data gaps and concave outlines with a skirt of long thin triangles that look like terrain and are not.

Expressed as a multiple of local spacing rather than as a distance, because the stored lattice is not the only sampling this has to survive: points added where the ground moves sharply make one area denser than another, and any fixed distance is then simultaneously too tight for the coarse part and too loose for the fine part. A factor measures each triangle against its own vertices and needs no retuning when the sampling changes.

The consequence to know when reading a served mesh: an empty area entirely enclosed by terrain - a lake, or a pocket the elevation service has no data for - is now spanned flat rather than left open, because nothing over it reaches the boundary to be removed. That is acceptable for a surface that is rendered; it is not a licence to treat the mesh as measured ground everywhere it has vertices.

On the present 100 m lattice this behaves like a limit of about 250 m. It only governs the outer edge: [DiGi\.Geometry\.PointCloud\.Core\.Query\.ErodedIndexes\(System\.Double\[\],System\.Double\[\],System\.Collections\.Generic\.List\{System\.Int32\[\]\},System\.Double\)](https://learn.microsoft.com/en-us/dotnet/api/digi.geometry.pointcloud.core.query.erodedindexes#digi-geometry-pointcloud-core-query-erodedindexes(system-double[]-system-double[]-system-collections-generic-list{system-int32[]}-system-double) 'DiGi\.Geometry\.PointCloud\.Core\.Query\.ErodedIndexes\(System\.Double\[\],System\.Double\[\],System\.Collections\.Generic\.List\{System\.Int32\[\]\},System\.Double\)') removes triangles from the boundary inwards, so a point missing from the interior keeps the triangles around it and reads as a flat spot rather than a hole.

```csharp
public static readonly double EdgeLengthFactor;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.WebAPI.Constants.Terrain.MaximumDensityCountyCount'></a>

## Terrain\.MaximumDensityCountyCount Field

The largest number of counties a single density request may name\.

A density costs the reading of every subdivision outline of the county it is asked for, so this is what keeps one request from pulling the administrative geometry of the whole country. Sweeping every county means several requests, which is also what makes the sweep interruptible.

```csharp
public static readonly int MaximumDensityCountyCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.GIS.WebAPI.Constants.Terrain.MaximumGapExtent'></a>

## Terrain\.MaximumGapExtent Field

The longest side, in model units, a gap request may ask for\.

Larger than the mesh endpoints admit, because a gap request returns coordinates rather than a triangulated surface and is meant for looking over a region at once. It is still bounded by [MaximumNodeCount](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.Terrain.MaximumNodeCount 'DiGi\.GIS\.WebAPI\.Constants\.Terrain\.MaximumNodeCount') at any given lattice.

```csharp
public static readonly double MaximumGapExtent;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.WebAPI.Constants.Terrain.MaximumNodeCount'></a>

## Terrain\.MaximumNodeCount Field

The largest number of lattice nodes a single coverage or gap request may generate\.

Checked against the requested area before any node is built, so an area and a lattice that would together exceed it are refused rather than started. This is the cap that holds when a large county meets a fine lattice, both of which are individually allowed.

```csharp
public static readonly long MaximumNodeCount;
```

#### Field Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.GIS.WebAPI.Constants.Terrain.MaximumRadius'></a>

## Terrain\.MaximumRadius Field

The largest search radius, in model units, a terrain request may ask for\.

The terrain endpoints are unauthenticated reads with no natural ceiling of their own: the radius alone decides how many stored points are gathered, triangulated and serialised, and the store is partitioned by county rather than capped by extent. Without this a single request can ask for the whole country.

The cap is a half-extent, so the largest search area is 4 km by 4 km. Counties are sampled onto a lattice between 10 m and 100 m, which puts the worst case at roughly 160 000 points. Raising this is safe only if the finest lattice is never queried at the new size - at 5 000 m the same lattice yields about a million points.

`const` rather than `static readonly` so the terrain mesh endpoints can carry it as a [System\.ComponentModel\.DataAnnotations\.RangeAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.rangeattribute 'System\.ComponentModel\.DataAnnotations\.RangeAttribute') maximum, which has to be a compile-time constant.

```csharp
public const double MaximumRadius = 2000;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.WebAPI.Constants.Terrain.MinimumGridSize'></a>

## Terrain\.MinimumGridSize Field

The finest lattice, in model units, a coverage or gap request may be measured against\.

The work of those endpoints rises with the square of how fine the lattice is: they generate every node of a county and decide each one against its outlines. A county of 1 000 square kilometres is 100 000 nodes at 100 m and 10 million at 10 m, and below that the request stops being a diagnostic and becomes a denial of service that anyone can send.

`const` rather than `static readonly` so the lattice endpoints can carry it as the floor of a [MinimumAttribute](DiGi.GIS.WebAPI.Classes.md#DiGi.GIS.WebAPI.Classes.MinimumAttribute 'DiGi\.GIS\.WebAPI\.Classes\.MinimumAttribute'), whose argument has to be a compile-time constant, the way [MaximumRadius](DiGi.GIS.WebAPI.Constants.md#DiGi.GIS.WebAPI.Constants.Terrain.MaximumRadius 'DiGi\.GIS\.WebAPI\.Constants\.Terrain\.MaximumRadius') became one for [System\.ComponentModel\.DataAnnotations\.RangeAttribute](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.rangeattribute 'System\.ComponentModel\.DataAnnotations\.RangeAttribute') (DiGi-Organization/DiGi.GIS.WebAPI#47).

```csharp
public const double MinimumGridSize = 10;
```

#### Field Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.GIS.WebAPI.Constants.Uri'></a>

## Uri Class

Provides constant URI values used throughout the PostgreSQL Web API application\.

```csharp
public static class Uri
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Uri
### Fields

<a name='DiGi.GIS.WebAPI.Constants.Uri.BaseAddress'></a>

## Uri\.BaseAddress Field

Gets or sets the base address for the Web API services\.

```csharp
public static readonly Uri BaseAddress;
```

#### Field Value
[System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')