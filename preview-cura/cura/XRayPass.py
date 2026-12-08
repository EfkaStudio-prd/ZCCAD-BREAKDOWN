# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\XRayPass.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 1617 bytes
import os.path
from UM.Resources import Resources as Resources
from UM.Application import Application as Application
from UM.PluginRegistry import PluginRegistry as PluginRegistry
from UM.View.RenderPass import RenderPass as RenderPass
from UM.View.RenderBatch import RenderBatch as RenderBatch
from UM.View.GL.OpenGL import OpenGL as OpenGL
from cura.Scene.CuraSceneNode import CuraSceneNode as CuraSceneNode
from UM.Scene.Iterator.DepthFirstIterator import DepthFirstIterator as DepthFirstIterator

class XRayPass(RenderPass):

    def __init__(self, width, height):
        super().__init__("xray", width, height)
        self._shader = None
        self._gl = OpenGL.getInstance().getBindingsObject()
        self._scene = Application.getInstance().getController().getScene()

    def render(self):
        if not self._shader:
            self._shader = OpenGL.getInstance().createShaderProgram(Resources.getPath(Resources.Shaders, "xray.shader"))
        batch = RenderBatch((self._shader), type=(RenderBatch.RenderType.NoType), backface_cull=False, blend_mode=(RenderBatch.BlendMode.Additive))
        for node in DepthFirstIterator(self._scene.getRoot()):
            if isinstance(node, CuraSceneNode):
                if node.getMeshData():
                    if node.isVisible():
                        batch.addItem(node.getWorldTransformation(copy=False), (node.getMeshData()), normal_transformation=(node.getCachedNormalMatrix()))
                    self.bind()
                    self._gl.glDisable(self._gl.GL_DEPTH_TEST)
                    batch.render(self._scene.getActiveCamera())
                    self._gl.glEnable(self._gl.GL_DEPTH_TEST)
                    self.release()

# okay decompiling cura_pyc/cura/XRayPass.pyc
