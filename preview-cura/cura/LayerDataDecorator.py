# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\LayerDataDecorator.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 866 bytes
from typing import Optional
from UM.Scene.SceneNodeDecorator import SceneNodeDecorator as SceneNodeDecorator
from cura.LayerData import LayerData as LayerData

class LayerDataDecorator(SceneNodeDecorator):
    __doc__ = "Simple decorator to indicate a scene node holds layer data."

    def __init__(self):
        super().__init__()
        self._layer_data = None

    def getLayerData(self) -> Optional["LayerData"]:
        return self._layer_data

    def setLayerData(self, layer_data: LayerData) -> None:
        self._layer_data = layer_data

    def __deepcopy__(self, memo) -> "LayerDataDecorator":
        copied_decorator = LayerDataDecorator()
        copied_decorator._layer_data = self._layer_data
        return copied_decorator

# okay decompiling cura_pyc/cura/LayerDataDecorator.pyc
