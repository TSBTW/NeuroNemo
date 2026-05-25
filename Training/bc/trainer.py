"""
Behavioral Cloning trainer (Architecture §5).

Consumes human-play demonstrations (JSONL/NPZ exported by DemoRecorder.cs), trains a
supervised policy mapping observation -> action, and exports an ONNX checkpoint that
ML-Agents warm-starts RL from (`initialize_from`).

This is a structured stub: the data schema and flow are correct; the model + training
loop are TODOs. Keep the observation encoder architecture identical to the ML-Agents
policy so weights are transferable.
"""

from __future__ import annotations
import argparse
import glob
import json
import os
from dataclasses import dataclass


# ---- Schema mirrors Assets/Scripts/Demo/DemoFrame.cs ----
OBS_KEYS = [
    "depthM", "pitchDeg", "rollDeg", "yawDeg",
    "ballastPct", "batteryPct",
    "currentEstX", "currentEstY", "currentEstZ",
]
ACTION_KEYS = ["buoyancyDelta", "yaw"]


@dataclass
class Demo:
    obs: list      # list[list[float]]
    actions: list  # list[list[float]]
    weight: float  # player-tier weight (Architecture §5 expertise tiers)


TIER_WEIGHTS = {"expert": 3.0, "veteran": 2.0, "skilled": 1.2, "novice": 0.5}


def load_jsonl(path: str) -> Demo:
    obs, actions, tier = [], [], "novice"
    with open(path, "r", encoding="utf-8") as f:
        for i, line in enumerate(f):
            rec = json.loads(line)
            if i == 0 and "playerTier" in rec:        # session header
                tier = rec.get("playerTier", "novice")
                continue
            if "obs" not in rec:
                continue
            o = rec["obs"]
            obs.append([float(o.get(k, 0.0)) for k in OBS_KEYS])
            a = rec["action"]
            actions.append([float(a.get(k, 0.0)) for k in ACTION_KEYS])
    return Demo(obs=obs, actions=actions, weight=TIER_WEIGHTS.get(tier, 0.5))


def load_corpus(demo_dir: str) -> list[Demo]:
    paths = sorted(glob.glob(os.path.join(demo_dir, "*.jsonl")))
    print(f"[bc] found {len(paths)} demo files in {demo_dir}")
    return [load_jsonl(p) for p in paths]


def train(demos: list[Demo], out_onnx: str):
    # TODO: build a torch MLP encoder matching the ML-Agents policy input size,
    # weight samples by demo.weight, MSE on continuous actions, then export ONNX.
    total = sum(len(d.obs) for d in demos)
    print(f"[bc] TODO: train on {total} frames across {len(demos)} sessions")
    print(f"[bc] TODO: export ONNX -> {out_onnx}")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--demo-dir", required=True, help="folder of *.jsonl from DemoRecorder")
    ap.add_argument("--out", default="bc_policy_v1.onnx")
    ap.add_argument("--min-quality", type=float, default=0.0, help="quality filter threshold")
    args = ap.parse_args()

    demos = load_corpus(args.demo_dir)
    # TODO: apply quality_filter.py before training
    train(demos, args.out)


if __name__ == "__main__":
    main()
