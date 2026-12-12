"""Offline analysis package for the VR exposure logging system."""

from pathlib import Path

__version__ = "1.0.0"

_assets_package = Path(__file__).resolve().parents[2] / "Assets" / "Scripts" / "Analysis" / "vrlog"
if _assets_package.is_dir():
    __path__.append(str(_assets_package))
