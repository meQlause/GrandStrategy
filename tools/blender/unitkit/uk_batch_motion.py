from mathutils import Vector
from mathutils.bvhtree import BVHTree


def check_clearance(objects, travel, path):
    hull = objects["body"]
    wheels = objects["gear"]
    points = [hull.matrix_world @ vertex.co for vertex in hull.data.vertices]
    tree = BVHTree.FromPolygons(points, [list(face.vertices) for face in hull.data.polygons], all_triangles=True)
    vertical = Vector((0, 0, 1))
    lower = []
    upper = []
    for vertex in wheels.data.vertices:
        location = wheels.matrix_world @ vertex.co
        above = tree.ray_cast(location + vertical * 100, -vertical)[0]
        below = tree.ray_cast(location - vertical * 100, vertical)[0]
        assert above and below, path
        lower.append(below.z - location.z)
        upper.append(above.z - location.z)
    if not max(lower) <= travel <= min(upper):
        print("GEAR", path.stem, max(lower), travel, min(upper), flush=True)


def check_group(objects, path):
    members = [part for part in objects if part.name.startswith("figure_")]
    if not members:
        return
    assert len(members) == 6, path
    for index, member in enumerate(members):
        center = member.matrix_world.translation
        for other in members[index + 1 :]:
            assert (center - other.matrix_world.translation).length > 1, path


def check_parts(meshes, stats, path):
    if "gear_retract_up_m" in stats:
        check_clearance(meshes, stats["gear_retract_up_m"], path)
    check_group(meshes.values(), path)
    for name in ("radar_dish", "rotor_tail", "rotor_main", "prop", "gear", "trolley", "spreader"):
        if name not in meshes:
            continue
        part = meshes[name]
        assert part.data.polygons, (name, path)
        assert part.matrix_world.translation.length > 0, (name, path)
