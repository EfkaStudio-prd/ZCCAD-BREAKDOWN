# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\CameraAnimation.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 880 bytes
from PyQt5.QtCore import QVariantAnimation, QEasingCurve
from PyQt5.QtGui import QVector3D
from UM.Math.Vector import Vector as Vector

class CameraAnimation(QVariantAnimation):

    def __init__(self, parent=None):
        super().__init__(parent)
        self._camera_tool = None
        self.setDuration(300)
        self.setEasingCurve(QEasingCurve.OutQuad)

    def setCameraTool(self, camera_tool):
        self._camera_tool = camera_tool

    def setStart(self, start):
        self.setStartValue(QVector3D(start.x, start.y, start.z))

    def setTarget(self, target):
        self.setEndValue(QVector3D(target.x, target.y, target.z))

    def updateCurrentValue(self, value):
        self._camera_tool.setOrigin(Vector(value.x(), value.y(), value.z()))

# okay decompiling cura_pyc/cura/CameraAnimation.pyc
