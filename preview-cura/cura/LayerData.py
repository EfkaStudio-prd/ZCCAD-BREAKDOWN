# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\LayerData.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 1104 bytes
from UM.Mesh.MeshData import MeshData as MeshData

class LayerData(MeshData):
    __doc__ = "Class to holds the layer mesh and information about the layers.\n\n    Immutable, use :py:class:`cura.LayerDataBuilder.LayerDataBuilder` to create one of these.\n    "

    def __init__(self, vertices=None, normals=None, indices=None, colors=None, uvs=None, file_name=None, center_position=None, layers=None, element_counts=None, attributes=None):
        super().__init__(vertices=vertices, normals=normals, indices=indices, colors=colors, uvs=uvs, file_name=file_name,
          center_position=center_position,
          attributes=attributes)
        self._layers = layers
        self._element_counts = element_counts

    def getLayer(self, layer):
        if layer in self._layers:
            return self._layers[layer]

    def getLayers(self):
        return self._layers

    def getElementCounts(self):
        return self._element_counts

# okay decompiling cura_pyc/cura/LayerData.pyc
