import json
import math
import sys


def script_args():
    argv = sys.argv
    return argv[argv.index("--") + 1:] if "--" in argv else []


def load_json(path):
    with open(path, encoding="utf-8") as handle:
        return json.load(handle)


def lin(code):
    code = code.lstrip("#")
    out = []
    for i in (0, 2, 4):
        c = int(code[i:i + 2], 16) / 255
        out.append(c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4)
    return tuple(out)


def palette(table):
    return {name: lin(code) for name, code in table.items()}


class Projection:
    def __init__(self, lon0, lat0):
        self.lon0, self.lat0 = lon0, lat0
        self.kx = 111.32 * math.cos(math.radians(lat0))
        self.ky = 110.57

    def xy(self, lon, lat):
        return (lon - self.lon0) * self.kx, (lat - self.lat0) * self.ky
