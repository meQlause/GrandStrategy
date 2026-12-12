import cc_paint_human as human
import cc_paint_nature as nature
from cc_layers import colour_countries
from cc_np import lerp
from cc_routes import paint_markers, paint_routes


def country_slots(layers, style, region_cfg):
    pol = dict(style["political"])
    palette = list(pol["palette"])
    index = colour_countries(layers["ids"], len(palette))
    names = {c["name"]: c["index"] for c in layers["meta"]["countries"]}
    for name, colour in region_cfg.get("country_colours", {}).items():
        if name in names:
            index[names[name]] = len(palette)
            palette.append(colour)
    return {**style, "political": {**pol, "palette": palette}}, index


def paint(layers, style, region_cfg):
    big, scale = layers["big"], layers["scale"]
    cities = layers["meta"]["cities"]
    land, lake = nature.water_masks(big, scale)
    col = nature.land_base(big, style)
    col = human.paint_fields(col, big, style)
    col = nature.paint_forest(col, big, style)
    col = nature.paint_relief(col, big, style)
    pol_style, slots = country_slots(layers, style, region_cfg)
    col = human.political(col, big, pol_style, slots)
    col = human.paint_urban(col, big, style)
    col = lerp(nature.paint_sea(big, style, scale), col, land)
    col = human.lines(col, big, style, land, lake)
    col = paint_routes(col, region_cfg["routes"], cities, layers["base"]["coast"], style, scale)
    col = paint_markers(col, cities, region_cfg["city_labels"], style, scale)
    return human.adjust(col, style)
