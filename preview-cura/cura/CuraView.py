# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\CuraView.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 1508 bytes
from PyQt5.QtCore import pyqtProperty, QUrl
from UM.Resources import Resources as Resources
from UM.View.View import View as View
from cura.CuraApplication import CuraApplication as CuraApplication

class CuraView(View):

    def __init__(self, parent=None, use_empty_menu_placeholder=False):
        super().__init__(parent)
        self._empty_menu_placeholder_url = QUrl.fromLocalFile(Resources.getPath(CuraApplication.ResourceTypes.QmlFiles, "EmptyViewMenuComponent.qml"))
        self._use_empty_menu_placeholder = use_empty_menu_placeholder

    @pyqtProperty(QUrl, constant=True)
    def mainComponent(self) -> QUrl:
        return self.getDisplayComponent("main")

    @pyqtProperty(QUrl, constant=True)
    def stageMenuComponent(self) -> QUrl:
        url = self.getDisplayComponent("menu")
        if not url.toString():
            if self._use_empty_menu_placeholder:
                url = self._empty_menu_placeholder_url
            return url

# okay decompiling cura_pyc/cura/CuraView.pyc
