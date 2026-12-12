# art/source: raw geo inputs (not committed)

Dataset files are ignored by git. Each `*.source.json` next to them stays tracked and records provider, licence and request. Re-fetch before running tools/blender/worldmap or tools/map.

| Ignored file | Where to fetch |
|---|---|
| world/ne_*.geojson | https://raw.githubusercontent.com/nvkelso/natural-earth-vector/master/geojson/<name>.geojson (same base name as the file) |
| world/etopo180_world_s5.nc, world/etopo180_*_s2.nc | NOAA ERDDAP griddap dataset etopo180 (https://upwell.pfeg.noaa.gov/erddap/griddap/etopo180.nc?altitude[(lat0):stride:(lat1)][(lon0):stride:(lon1)]); stride 5 for world, stride 2 for regions; bounds per region as in tools/blender/worldmap/world.json |
| dem/etopo180_java_bali.csv | same ERDDAP dataset, request `altitude[(-11.5):1:(-3.5)][(103.0):1:(118.0)]` as .csv |

Files go under the same relative folder (art/source/world, art/source/dem).
