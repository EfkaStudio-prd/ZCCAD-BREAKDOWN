# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\PickingPass.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 4022 bytes
from typing import Optional, TYPE_CHECKING
from UM.Qt.QtApplication import QtApplication as QtApplication
from UM.Logger import Logger as Logger
from UM.Math.Vector import Vector as Vector
from UM.Resources import Resources as Resources
from UM.View.RenderPass import RenderPass as RenderPass
from UM.View.GL.OpenGL import OpenGL as OpenGL
from UM.View.GL.ShaderProgram import InvalidShaderProgramError
from UM.View.RenderBatch import RenderBatch as RenderBatch
from UM.Scene.Iterator.DepthFirstIterator import DepthFirstIterator as DepthFirstIterator
if TYPE_CHECKING:
    from UM.View.GL.ShaderProgram import ShaderProgram as ShaderProgram

class PickingPass(RenderPass):
    __doc__ = "A :py:class:`Uranium.UM.View.RenderPass` subclass that renders a the distance of selectable objects from the\n    active camera to a texture.\n\n    The texture is used to map a 2d location (eg the mouse location) to a world space position\n\n    .. note:: that in order to increase precision, the 24 bit depth value is encoded into all three of the R,G & B channels\n    "

    def __init__(self, width, height):
        super().__init__("picking", width, height)
        self._renderer = QtApplication.getInstance().getRenderer()
        self._shader = None
        self._scene = QtApplication.getInstance().getController().getScene()

    def render(self) -> None:
        if not self._shader:
            try:
                self._shader = OpenGL.getInstance().createShaderProgram(Resources.getPath(Resources.Shaders, "camera_distance.shader"))
            except InvalidShaderProgramError:
                Logger.error("Unable to compile shader program: camera_distance.shader")
                return
        width, height = self.getSize()
        self._gl.glViewport(0, 0, width, height)
        self._gl.glClearColor(1.0, 1.0, 1.0, 0.0)
        self._gl.glClear(self._gl.GL_COLOR_BUFFER_BIT | self._gl.GL_DEPTH_BUFFER_BIT)
        batch = RenderBatch(self._shader)
        for node in DepthFirstIterator(self._scene.getRoot()):
            if node.callDecoration("isSliceable"):
                if node.getMeshData():
                    if node.isVisible():
                        batch.addItem(node.getWorldTransformation(copy=False), (node.getMeshData()), normal_transformation=(node.getCachedNormalMatrix()))
                    self.bind()
                    batch.render(self._scene.getActiveCamera())
                    self.release()

    def getPickedDepth(self, x: int, y: int) -> float:
        """Get the distance in mm from the camera to at a certain pixel coordinate.

        :param x: x component of coordinate vector in pixels
        :param y: y component of coordinate vector in pixels
        :return: distance in mm from the camera to pixel coordinate
        """
        output = self.getOutput()
        window_size = self._renderer.getWindowSize()
        px = (0.5 + x / 2.0) * window_size[0]
        py = (0.5 + y / 2.0) * window_size[1]
        if not px < 0:
            if px > output.width() - 1 or py < 0 or py > output.height() - 1:
                return -1
            distance = output.pixel(px, py)
            distance = (distance & 16777215) / 1000.0
            return distance

    def getPickedPosition(self, x: int, y: int) -> Vector:
        """Get the world coordinates of a picked point

        :param x: x component of coordinate vector in pixels
        :param y: y component of coordinate vector in pixels
        :return: vector of the world coordinate
        """
        distance = self.getPickedDepth(x, y)
        camera = self._scene.getActiveCamera()
        if camera:
            return camera.getRay(x, y).getPointAlongRay(distance)
        return Vector()

# okay decompiling cura_pyc/cura/PickingPass.pyc
