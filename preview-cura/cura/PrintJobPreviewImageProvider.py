# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\PrintJobPreviewImageProvider.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 1317 bytes
from PyQt5.QtGui import QImage
from PyQt5.QtQuick import QQuickImageProvider
from PyQt5.QtCore import QSize
from UM.Application import Application as Application
from typing import Tuple

class PrintJobPreviewImageProvider(QQuickImageProvider):

    def __init__(self):
        super().__init__(QQuickImageProvider.Image)

    def requestImage(self, id: str, size: QSize) -> Tuple[(QImage, QSize)]:
        """Request a new image.

        :param id: id of the requested image
        :param size: is not used defaults to QSize(15, 15)
        :return: an tuple containing the image and size
        """
        uuid = id[id.find("/") + 1:]
        for output_device in Application.getInstance().getOutputDeviceManager().getOutputDevices():
            if not hasattr(output_device, "printJobs"):
                pass
            else:
                for print_job in output_device.printJobs:
                    if print_job.key == uuid:
                        if print_job.getPreviewImage():
                            return (print_job.getPreviewImage(), QSize(15, 15))
                        else:
                            return (
                             QImage(), QSize(15, 15))

                return (
                 QImage(), QSize(15, 15))

# okay decompiling cura_pyc/cura/PrintJobPreviewImageProvider.pyc
