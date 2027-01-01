# Bulk read routes

The read routes of the GIS Web API that give data in bulk
([DiGi.GIS.WebAPI#117](https://github.com/DiGi-Organization/DiGi.GIS.WebAPI/issues/117)).

## What is bulk

A route is bulk when one request can return the records of many buildings or other objects, or of a whole area: by
county, subdivision, area, bounding box, circle, list of references or page.

Not bulk: a read of one object; counts, summaries, coverage and comparisons; dictionaries (codes, columns, categories,
statistical units, weather stations); searches by name or address; the routes of the annotation and maintenance tools
that only report on the data; everything that writes.

## State

Every route of this service is counted per caller (account, access key or address). **Nothing is refused and there is
no limit yet.** Limits and the date from which a bulk read needs an account are still to be set.

Each action below carries `[BulkRead]`. A fact in `DiGi.Test` keeps this table and the attributes the same.
`Scripts/ReadCallerUsage.ps1 -BulkOnly` totals these routes alone.

## Routes

| Method | Route |
|--------|-------|
| GET | `gis/AdministrativeAreal2D/itemsbyadministrativearealtype` |
| GET | `gis/AdministrativeAreal2D/itemsbyboundingbox` |
| GET | `gis/AdministrativeAreal2D/itemsbycircle` |
| GET | `gis/AdministrativeAreal2D/itemsbycode` |
| POST | `gis/AdministrativeAreal2D/itemsbycodes` |
| POST | `gis/AdministrativeAreal2D/itemsbyids` |
| GET | `gis/Building2D/building2Dreferencesbyadministrativeareal2Did` |
| GET | `gis/Building2D/point2dsbyadministrativeareal2Did` |
| GET | `gis/Building2D/centroidsbyadministrativeareal2Did` |
| GET | `gis/Building2D/centroidsbycountyid` |
| POST | `gis/Building2D/building2Dreferencesbypagingparameter` |
| GET | `gis/Building2D/itemsbyboundingbox` |
| POST | `gis/Building2D/itemsbybuilding2Dreferences` |
| GET | `gis/Building2D/itemsbycircle` |
| GET | `gis/Building2D/itemsbycountyid` |
| POST | `gis/Building2D/itemsbyreferences` |
| POST | `gis/Building2D/point2dsbyreferences` |
| GET | `gis/Building2D/referencesbycountyid` |
| POST | `gis/Building/itemsbyreferences` |
| POST | `gis/BuildingData/bystreet` |
| POST | `gis/BuildingData/tablebybuildingdatabypagingparameter` |
| POST | `gis/BuildingData/tablebybuildingdatabyreferencesparameter` |
| POST | `gis/BuildingData/tablebybuildingdatabysubdivisionidsparameter` |
| POST | `gis/BuildingData/tablebyfiltergroup` |
| GET | `gis/BuildingHeatDemand/byreferences` |
| GET | `gis/BuildingModel/itemsbycircle` |
| GET | `gis/BuildingModel/itemsbyreferences` |
| GET | `gis/BuildingModel/itemsbycountyid` |
| GET | `gis/BuildingSolarRadiation/referencesbycountyid` |
| GET | `gis/OccupancyData/building2d/subdivisionsnapshotbycountyid` |
| GET | `gis/OccupancyData/building2d/snapshotbycountyid` |
| GET | `gis/OrtoArea/imagebyboundingbox` |
| GET | `gis/OrtoArea/labelsbyboundingbox` |
| GET | `gis/OrtoArea/labelsexport` |
| POST | `gis/OrtoDatas/ortodatasreferencesbyreferences` |
| POST | `gis/OrtoDatas/ortodatasreferencesbybuilding2dreferences` |
| GET | `gis/OrtoDatas/ortodatasreferencesbycountyid` |
| GET | `gis/Terrain/mesh3dbycircle` |
| GET | `gis/Terrain/mesh3dbyboundingbox` |
| POST | `gis/YearBuiltData/itemsbyreferences` |
| GET | `gis/YearBuiltData/referencesbycountyid` |
