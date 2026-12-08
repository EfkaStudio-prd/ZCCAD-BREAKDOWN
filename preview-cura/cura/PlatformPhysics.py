# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\PlatformPhysics.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 11427 bytes

from PyQt5.QtCore import QTimer
from shapely.errors import TopologicalError
from UM.Application import Application as Application
from UM.Logger import Logger as Logger
from UM.Scene.SceneNode import SceneNode as SceneNode
from UM.Scene.Iterator.BreadthFirstIterator import BreadthFirstIterator as BreadthFirstIterator
from UM.Math.Vector import Vector as Vector
from UM.Scene.Selection import Selection as Selection
from UM.Scene.SceneNodeSettings import SceneNodeSettings as SceneNodeSettings
from cura.Scene.ConvexHullDecorator import ConvexHullDecorator as ConvexHullDecorator
from cura.Operations import PlatformPhysicsOperation
from cura.Scene import ZOffsetDecorator
import random

class PlatformPhysics:

    def __init__(self, controller, volume):
        super().__init__()
        self._controller = controller
        self._controller.getScene().sceneChanged.connect(self._onSceneChanged)
        self._controller.toolOperationStarted.connect(self._onToolOperationStarted)
        self._controller.toolOperationStopped.connect(self._onToolOperationStopped)
        self._build_volume = volume
        self._enabled = True
        self._change_timer = QTimer()
        self._change_timer.setInterval(100)
        self._change_timer.setSingleShot(True)
        self._change_timer.timeout.connect(self._onChangeTimerFinished)
        self._move_factor = 1.1
        self._max_overlap_checks = 10
        self._minimum_gap = 2
        Application.getInstance().getPreferences().addPreference("physics/automatic_push_free", False)
        Application.getInstance().getPreferences().addPreference("physics/automatic_drop_down", True)

    def _onSceneChanged(self, source):
        if not source.callDecoration("isSliceable"):
            return
        self._change_timer.start()

    def _onChangeTimerFinished(self):
        # DECOMPILER NOTE: method body could not be recovered (bytecode parse failure).
        raise NotImplementedError("decompiler lost body: _onChangeTimerFinished")

    def _onToolOperationStarted(self, tool):
        self._enabled = False

    def _onToolOperationStopped(self, tool):
        if tool.getPluginId() == "SelectionTool":
            return
        if tool.getPluginId() == "TranslateTool":
            for node in Selection.getAllSelectedObjects():
                if node.getBoundingBox() and node.getBoundingBox().bottom < 0:
                    if not node.getDecorator(ZOffsetDecorator.ZOffsetDecorator):
                        node.addDecorator(ZOffsetDecorator.ZOffsetDecorator())
                    node.callDecoration("setZOffset", node.getBoundingBox().bottom)
                else:
                    if node.getDecorator(ZOffsetDecorator.ZOffsetDecorator):
                        node.removeDecorator(ZOffsetDecorator.ZOffsetDecorator)

        self._enabled = True
        self._onChangeTimerFinished()
