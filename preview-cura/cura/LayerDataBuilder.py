# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\LayerDataBuilder.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 5017 bytes
from .Layer import Layer
from .LayerPolygon import LayerPolygon
from UM.Mesh.MeshBuilder import MeshBuilder as MeshBuilder
from .LayerData import LayerData
import numpy
from typing import Dict, Optional

class LayerDataBuilder(MeshBuilder):
    __doc__ = "Builder class for constructing a :py:class:`cura.LayerData.LayerData` object"

    def __init__(self):
        super().__init__()
        self._layers = {}
        self._element_counts = {}

    def addLayer(self, layer: int) -> None:
        if layer not in self._layers:
            self._layers[layer] = Layer(layer)

    def getLayer(self, layer: int) -> Optional[Layer]:
        return self._layers.get(layer)

    def getLayers(self) -> Dict[(int, Layer)]:
        return self._layers

    def getElementCounts(self) -> Dict[(int, int)]:
        return self._element_counts

    def setLayerHeight(self, layer: int, height: float) -> None:
        if layer not in self._layers:
            self.addLayer(layer)
        self._layers[layer].setHeight(height)

    def setLayerThickness(self, layer: int, thickness: float) -> None:
        if layer not in self._layers:
            self.addLayer(layer)
        self._layers[layer].setThickness(thickness)

    def build(self, material_color_map, line_type_brightness=1.0):
        """Return the layer data as :py:class:`cura.LayerData.LayerData`.

        :param material_color_map: [r, g, b, a] for each extruder row.
        :param line_type_brightness: compatibility layer view uses line type brightness of 0.5
        """
        vertex_count = 0
        index_count = 0
        for (layer, data) in self._layers.items():
            vertex_count += data.lineMeshVertexCount()
            index_count += data.lineMeshElementCount()

        vertices = numpy.empty((vertex_count, 3), numpy.float32)
        line_dimensions = numpy.empty((vertex_count, 2), numpy.float32)
        colors = numpy.empty((vertex_count, 4), numpy.float32)
        indices = numpy.empty((index_count, 2), numpy.int32)
        feedrates = numpy.empty(vertex_count, numpy.float32)
        extruders = numpy.empty(vertex_count, numpy.float32)
        line_types = numpy.empty(vertex_count, numpy.float32)
        vertex_offset = 0
        index_offset = 0
        for (layer, data) in sorted(self._layers.items()):
            (vertex_offset, index_offset) = data.build(vertex_offset, index_offset, vertices, colors, line_dimensions, feedrates, extruders, line_types, indices)
            self._element_counts[layer] = data.elementCount

        self.addVertices(vertices)
        colors[:, 0:3] *= line_type_brightness
        self.addColors(colors)
        self.addIndices(indices.flatten())
        material_colors = numpy.zeros((line_dimensions.shape[0], 4), dtype=(numpy.float32))
        for extruder_nr in range(material_color_map.shape[0]):
            material_colors[extruders == extruder_nr] = material_color_map[extruder_nr]

        material_colors[line_types == LayerPolygon.MoveCombingType] = colors[line_types == LayerPolygon.MoveCombingType]
        material_colors[line_types == LayerPolygon.MoveRetractionType] = colors[line_types == LayerPolygon.MoveRetractionType]
        attributes = {'line_dimensions':{'value':line_dimensions, 
          'opengl_name':"a_line_dim", 
          'opengl_type':"vector2f"}, 
         'extruders':{'value':extruders, 
          'opengl_name':"a_extruder", 
          'opengl_type':"float"}, 
         'colors':{'value':material_colors, 
          'opengl_name':"a_material_color", 
          'opengl_type':"vector4f"}, 
         'line_types':{'value':line_types, 
          'opengl_name':"a_line_type", 
          'opengl_type':"float"}, 
         'feedrates':{'value':feedrates, 
          'opengl_name':"a_feedrate", 
          'opengl_type':"float"}}
        return LayerData(vertices=(self.getVertices()), normals=(self.getNormals()), indices=(self.getIndices()), colors=(self.getColors()),
          uvs=(self.getUVCoordinates()),
          file_name=(self.getFileName()),
          center_position=(self.getCenterPosition()),
          layers=(self._layers),
          element_counts=(self._element_counts),
          attributes=attributes)

# okay decompiling cura_pyc/cura/LayerDataBuilder.pyc
