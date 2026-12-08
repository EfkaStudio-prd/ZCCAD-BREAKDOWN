# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\CuraPackageManager.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 2525 bytes
from typing import List, Tuple, TYPE_CHECKING, Optional
from cura.CuraApplication import CuraApplication as CuraApplication
from cura.Settings.GlobalStack import GlobalStack as GlobalStack
from UM.PackageManager import PackageManager as PackageManager
from UM.Resources import Resources as Resources
if TYPE_CHECKING:
    from UM.Qt.QtApplication import QtApplication as QtApplication
    from PyQt5.QtCore import QObject

class CuraPackageManager(PackageManager):

    def __init__(self, application, parent=None):
        super().__init__(application, parent)

    def initialize(self):
        self._installation_dirs_dict["materials"] = Resources.getStoragePath(CuraApplication.ResourceTypes.MaterialInstanceContainer)
        self._installation_dirs_dict["qualities"] = Resources.getStoragePath(CuraApplication.ResourceTypes.QualityInstanceContainer)
        super().initialize()

    def getMachinesUsingPackage(self, package_id: str) -> Tuple[(List[Tuple[(GlobalStack, str, str)]], List[Tuple[(GlobalStack, str, str)]])]:
        """Returns a list of where the package is used

        It loops through all the package contents and see if some of the ids are used.

        :param package_id: package id to search for
        :return: empty if it is never used, otherwise a list consisting of 3-tuples
        """
        ids = self.getPackageContainerIds(package_id)
        container_stacks = self._application.getContainerRegistry().findContainerStacks()
        global_stacks = [container_stack for container_stack in container_stacks if isinstance(container_stack, GlobalStack)]
        machine_with_materials = []
        machine_with_qualities = []
        for container_id in ids:
            for global_stack in global_stacks:
                for extruder_nr, extruder_stack in enumerate(global_stack.extruderList):
                    if container_id in (extruder_stack.material.getId(), extruder_stack.material.getMetaData().get("base_file")):
                        machine_with_materials.append((global_stack, str(extruder_nr), container_id))
                    if container_id == extruder_stack.quality.getId():
                        machine_with_qualities.append((global_stack, str(extruder_nr), container_id))

            return (
             machine_with_materials, machine_with_qualities)

# okay decompiling cura_pyc/cura/CuraPackageManager.pyc
