# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\Layer.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 4847 bytes
from typing import List
import numpy
from UM.Mesh.MeshBuilder import MeshBuilder as MeshBuilder
from UM.Mesh.MeshData import MeshData as MeshData
from cura.LayerPolygon import LayerPolygon as LayerPolygon

class Layer:

    def __init__(self, layer_id: int) -> None:
        self._id = layer_id
        self._height = 0.0
        self._thickness = 0.0
        self._polygons = []
        self._element_count = 0

    @property
    def height(self):
        return self._height

    @property
    def thickness(self):
        return self._thickness

    @property
    def polygons(self) -> List[LayerPolygon]:
        return self._polygons

    @property
    def elementCount(self):
        return self._element_count

    def setHeight(self, height: float) -> None:
        self._height = height

    def setThickness(self, thickness: float) -> None:
        self._thickness = thickness

    def lineMeshVertexCount(self) -> int:
        result = 0
        for polygon in self._polygons:
            result += polygon.lineMeshVertexCount()

        return result

    def lineMeshElementCount(self) -> int:
        result = 0
        for polygon in self._polygons:
            result += polygon.lineMeshElementCount()

        return result

    def build(self, vertex_offset, index_offset, vertices, colors, line_dimensions, feedrates, extruders, line_types, indices):
        result_vertex_offset = vertex_offset
        result_index_offset = index_offset
        self._element_count = 0
        for polygon in self._polygons:
            polygon.build(result_vertex_offset, result_index_offset, vertices, colors, line_dimensions, feedrates, extruders, line_types, indices)
            result_vertex_offset += polygon.lineMeshVertexCount()
            result_index_offset += polygon.lineMeshElementCount()
            self._element_count += polygon.elementCount

        return (
         result_vertex_offset, result_index_offset)

    def createMesh(self) -> MeshData:
        return self.createMeshOrJumps(True)

    def createJumps(self) -> MeshData:
        return self.createMeshOrJumps(False)

    _Layer__index_pattern = numpy.array([[0,3,2,0,1,3]], dtype=(numpy.int32))

    def createMeshOrJumps(self, make_mesh: bool) -> MeshData:
        builder = MeshBuilder()
        line_count = 0
        if make_mesh:
            for polygon in self._polygons:
                line_count += polygon.meshLineCount

        else:
            for polygon in self._polygons:
                line_count += polygon.jumpCount

        builder.reserveFaceAndVertexCount(2 * line_count, 4 * line_count)
        for polygon in self._polygons:
            index_mask = numpy.logical_not(polygon.jumpMask) if make_mesh else polygon.jumpMask
            points = numpy.concatenate((polygon.data[:-1], polygon.data[1:]), 1)[index_mask.ravel()]
            line_types = polygon.types[index_mask]
            if make_mesh:
                points[polygon.isInfillOrSkinType(line_types), 1::3] -= 0.01
            else:
                points[:, 1::3] += 0.01
            normals = numpy.tile(polygon.getNormals()[index_mask.ravel()], (1, 2))
            normals *= polygon.lineWidths[index_mask.ravel()] / 2
            f_points = numpy.concatenate((points - normals, points + normals), 1).reshape((-1,
                                                                                           3))
            f_indices = (self._Layer__index_pattern + numpy.arange(0, (4 * len(normals)), 4, dtype=(numpy.int32)).reshape((-1,
                                                                                                                           1))).reshape((-1,
                                                                                                                                         3))
            f_colors = numpy.repeat(polygon.mapLineTypeToColor(line_types), 4, 0)
            builder.addFacesWithColor(f_points, f_indices, f_colors)

        return builder.build()

# okay decompiling cura_pyc/cura/Layer.pyc
