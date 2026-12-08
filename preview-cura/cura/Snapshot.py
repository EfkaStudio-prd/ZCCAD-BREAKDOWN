# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\Snapshot.py
# Compiled at: 2021-11-03 14:52:31
# Size of source mod 2**32: 5350 bytes
import numpy
from PyQt5 import QtCore
from cura.PreviewPass import PreviewPass as PreviewPass
from cura.Scene import ConvexHullNode
from UM.Application import Application as Application
from UM.Math.AxisAlignedBox import AxisAlignedBox as AxisAlignedBox
from UM.Math.Matrix import Matrix as Matrix
from UM.Math.Vector import Vector as Vector
from UM.Mesh.MeshData import transformVertices
from UM.Scene.Camera import Camera as Camera
from UM.Scene.Iterator.DepthFirstIterator import DepthFirstIterator as DepthFirstIterator

class Snapshot:

    @staticmethod
    def snapshot(width=300, height=300):
        scene = Application.getInstance().getController().getScene()
        active_camera = scene.getActiveCamera()
        render_width, render_height = Application.getInstance().getRenderer().getWindowSize()
        preview_pass = PreviewPass(render_width, render_height)
        root = scene.getRoot()
        camera = Camera("snapshot", root)
        bbox = None
        hulls = None
        for node in DepthFirstIterator(root):
            if type(node) == ConvexHullNode:
                print(node)
            if node.callDecoration("isSliceable"):
                if node.getMeshData():
                    if node.isVisible():
                        if bbox is None:
                            bbox = node.getBoundingBox()
                        else:
                            bbox = bbox + node.getBoundingBox()
                        convex_hull = node.getMeshData().getConvexHullTransformedVertices(node.getWorldTransformation())
                        if hulls is None:
                            hulls = convex_hull
                        else:
                            hulls = numpy.concatenate((hulls, convex_hull), axis=0)

        if bbox is None:
            bbox = AxisAlignedBox()
        look_at = bbox.center
        size = max(bbox.width, bbox.height, bbox.depth * 0.5)
        projection_matrix = Matrix()
        projection_matrix.setPerspective(30, render_width / render_height, 1, 500)
        camera.setProjectionMatrix(projection_matrix)
        looking_from_offset = Vector(1, 1, 2)
        if size > 0:
            looking_from_offset = looking_from_offset * size * 1.3
        camera.setViewportSize(render_width, render_height)
        camera.setWindowSize(render_width, render_height)
        camera.setPosition(look_at + looking_from_offset)
        camera.lookAt(look_at)
        hulls4 = numpy.ones((hulls.shape[0], 4))
        hulls4[:, :-1] = hulls
        preview_pass.setCamera(camera)
        preview_pass.setSize(render_width, render_height)
        preview_pass.render()
        pixel_output = preview_pass.getOutput()
        print("Calculating image coordinates...")
        view = camera.getWorldTransformation().getInverse()
        min_x, max_x, min_y, max_y = (render_width, 0, render_height, 0)
        for hull_coords in hulls4:
            projected_position = view.getData().dot(hull_coords)
            projected_position2 = projection_matrix.getData().dot(projected_position)
            xx = projected_position2[0] / projected_position2[2] / 2.0
            yy = projected_position2[1] / projected_position2[2] / 2.0
            x = int(render_width / 2 + xx * render_width / 2)
            y = int(render_height / 2 + yy * render_height / 2)
            min_x = min(x, min_x)
            max_x = max(x, max_x)
            min_y = min(y, min_y)
            max_y = max(y, max_y)

        print(min_x, max_x, min_y, max_y)
        if max_x - min_x >= max_y - min_y:
            min_y, max_y = int((max_y + min_y) / 2 - (max_x - min_x) / 2), int((max_y + min_y) / 2 + (max_x - min_x) / 2)
        else:
            min_x, max_x = int((max_x + min_x) / 2 - (max_y - min_y) / 2), int((max_x + min_x) / 2 + (max_y - min_y) / 2)
        copy_pixel_output = pixel_output.copy(min_x, min_y, max_x - min_x, max_y - min_y)
        image = copy_pixel_output.scaledToHeight(height, QtCore.Qt.SmoothTransformation)
        cropped_image = image.copy(image.width() // 2 - width // 2, 0, width, height)
        return cropped_image

# okay decompiling cura_pyc/cura/Snapshot.pyc
