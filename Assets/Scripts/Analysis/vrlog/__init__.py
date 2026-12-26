"""vrlog - offline analysis pipeline for the VR exposure logging system.

Reads the per-session feature files written on the headset, imports
questionnaire data, merges both, computes longitudinal change and
behaviour-questionnaire associations, and writes CSV/XLSX + HTML reports.
"""
from pkgutil import extend_path

__path__ = extend_path(__path__, __name__)

__version__ = "1.0.0"
