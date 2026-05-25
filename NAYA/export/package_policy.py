"""
NAYA policy export packager (Architecture §7).

Bundles a trained pilot policy + metadata into the export package NAYA's Robotics Engineer
Service ingests (Memory System + Capability Registry + Deployment Manager).

Structured stub: the manifest schema is correct; ONNX validation + upload are TODOs.
"""

from __future__ import annotations
import argparse
import json
import os
import shutil


def build_manifest(policy_id: str, **kw) -> dict:
    return {
        "policy_id": policy_id,
        "vehicle_class": kw.get("vehicle_class", "auv_glider"),
        "target_hardware": kw.get("target_hardware", "geery_glider_v1"),
        "naya_capability_requirements": {
            "sensors": ["stereo_camera", "depth_sensor", "imu"],
            "actuators": ["variable_buoyancy_unit", "yaw_tail"],
            "limits": {"max_depth_m": 20, "cruise_speed_mps": 0.4},
        },
        "training_scenes": kw.get("training_scenes", []),
        "bc_demo_count": kw.get("bc_demo_count", 0),
        "rl_steps": kw.get("rl_steps", 0),
        "eval_coverage_pct": kw.get("eval_coverage_pct", 0.0),
        "eval_collision_rate": kw.get("eval_collision_rate", 0.0),
        "neuronemo_version": kw.get("neuronemo_version", "0.1.0"),
        "onnx_opset": 17,
    }


def package(policy_onnx: str, out_dir: str, policy_id: str):
    os.makedirs(out_dir, exist_ok=True)
    # TODO: validate ONNX opset/inputs match capability_requirements
    shutil.copy(policy_onnx, os.path.join(out_dir, "pilot_policy.onnx"))
    with open(os.path.join(out_dir, "manifest.json"), "w", encoding="utf-8") as f:
        json.dump(build_manifest(policy_id), f, indent=2)
    print(f"[naya] packaged {policy_id} → {out_dir}")
    print("[naya] TODO: POST to /naya/policies/import (see upload_to_naya.py)")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--policy", required=True, help="trained pilot_policy.onnx")
    ap.add_argument("--out", default="./naya_policy_export")
    ap.add_argument("--id", default="geery_glider_reef_survey_v1")
    args = ap.parse_args()
    package(args.policy, args.out, args.id)


if __name__ == "__main__":
    main()
