# decompyle3 version 3.9.3
# Python bytecode version base 3.8.0 (3413)
# Decompiled from: Python 3.8.20 (default, Oct  2 2024, 16:34:12) 
# [Clang 18.1.8 ]
# Embedded file name: F:\Cura410\Build\cura-build-4.10.0\build\inst\lib\python3.8\site-packages\cura\ApplicationMetadata.py
# Compiled at: 2021-11-02 15:16:25
# Size of source mod 2**32: 2048 bytes
DEFAULT_CURA_APP_NAME = "cura"
DEFAULT_CURA_DISPLAY_NAME = "Ultimaker Cura"
DEFAULT_CURA_VERSION = "master"
DEFAULT_CURA_BUILD_TYPE = ""
DEFAULT_CURA_DEBUG_MODE = False
CuraSDKVersion = "7.8.0"
try:
    from cura.CuraVersion import CuraAppName
    if CuraAppName == "":
        CuraAppName = DEFAULT_CURA_APP_NAME
except ImportError:
    CuraAppName = DEFAULT_CURA_APP_NAME
else:
    try:
        from cura.CuraVersion import CuraVersion as CuraVersion
        if CuraVersion == "":
            CuraVersion = DEFAULT_CURA_VERSION
    except ImportError:
        CuraVersion = DEFAULT_CURA_VERSION
    else:
        try:
            from cura.CuraVersion import CuraBuildType
        except ImportError:
            CuraBuildType = DEFAULT_CURA_BUILD_TYPE
        else:
            try:
                from cura.CuraVersion import CuraDebugMode
            except ImportError:
                CuraDebugMode = DEFAULT_CURA_DEBUG_MODE
            else:
                __ENTERPRISE_VERSION_TYPE = "enterprise"
                IsEnterpriseVersion = CuraBuildType.lower() == __ENTERPRISE_VERSION_TYPE
try:
    from cura.CuraVersion import CuraAppDisplayName
    if CuraAppDisplayName == "":
        CuraAppDisplayName = DEFAULT_CURA_DISPLAY_NAME
    if IsEnterpriseVersion:
        CuraAppDisplayName = CuraAppDisplayName + " Enterprise"
except ImportError:
    CuraAppDisplayName = DEFAULT_CURA_DISPLAY_NAME

# okay decompiling cura_pyc/cura/ApplicationMetadata.pyc
