from pathlib import Path

REPO = Path(__file__).resolve().parents[3]
GEO = REPO / "sources" / "geo"
DEFAULT_OUT = Path(r"C:\Users\Ardial\GrandStrategy_data\hd_map")
RAW_BLUEMARBLE = Path(r"C:\Users\Ardial\GrandStrategy_data\raw\bluemarble\world.200408.3x21600x10800.jpg")

PLANE_WIDTH_KM = 35600.0
LEVEL0_W = 4096
LEVEL0_H = 2048
TILE = 512
GUTTER = 2
CORE = TILE - 2 * GUTTER
MARGIN = 64
SUPERSAMPLE = 2

COAST_RANGE_PX = 8.0
COAST_WIDE_PX = 48.0
BORDER_RANGE_PX = 8.0
RIVER_RANGE_PX = 8.0
LAKE_RANGE_PX = 8.0

HEIGHT_OFFSET_M = -10800.0
HEIGHT_STEP_M = 0.3

EXAGGERATION = 4.0
AO_RADIUS_PX = 28
AO_DIRECTIONS = 8
SUN_AZIMUTH_DEG = 315.0
SUN_ALTITUDE_DEG = 40.0

GROUP_NAMES = [
    "broadleaf_forest",
    "needleleaf_forest",
    "cropland",
    "grass_savanna",
    "shrub_steppe",
    "desert_bare",
    "snow_ice",
    "wetland",
]

IGBP_TO_GROUPS = {
    1: {1: 1.0},
    2: {0: 1.0},
    3: {1: 1.0},
    4: {0: 1.0},
    5: {0: 0.5, 1: 0.5},
    6: {4: 1.0},
    7: {4: 1.0},
    8: {3: 0.6, 0: 0.4},
    9: {3: 1.0},
    10: {3: 1.0},
    11: {7: 1.0},
    12: {2: 1.0},
    13: {2: 1.0},
    14: {2: 0.6, 3: 0.4},
    15: {6: 1.0},
    16: {5: 1.0},
}

ISO_FIX = {
    "KOS": "YUG", "SRB": "YUG", "MNE": "YUG", "SSD": "SDN", "SOL": "SOM", "SDS": "SDN",
    "CYN": "CYP", "SAH": "MAR", "PSX": "ISR", "PSE": "ISR", "TLS": "IDN", "ATA": "",
}
