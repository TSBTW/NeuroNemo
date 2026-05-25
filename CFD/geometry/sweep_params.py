"""
CFD design-space sweep (Architecture §23).

Generates a Latin-Hypercube sample over the 9 Eureka parameters (+ surface condition),
then batch-builds STL via headless OpenSCAD for the CFD pipeline. ~300–500 well-chosen
points are enough to train the Tier-1 surrogate; the bounded Eureka envelope means the
surrogate never has to extrapolate.

Structured stub: parameter ranges + the OpenSCAD invocation are real; wire to OpenFOAM/
VSPAERO drivers downstream.
"""

from __future__ import annotations
import argparse
import itertools
import os
import subprocess

# Parameter envelope (must match Eureka guard rails + VehicleProfile ranges)
PARAM_RANGES = {
    "body_width":       (0.20, 0.40),
    "body_length":      (0.30, 0.55),
    "nose_fullness":    (0.0, 1.0),
    "max_thickness":    (0.20, 0.50),
    "tail_taper":       (0.0, 1.0),
    "body_camber":      (-0.6, 0.2),
    "wing_span":        (0.20, 0.45),
    "wing_upper_curve": (-0.5, 0.5),
    "wing_lower_curve": (-0.5, 0.5),
}


def latin_hypercube(n: int, seed: int = 0):
    """Minimal LHS without external deps. Returns list of param dicts."""
    import random
    rng = random.Random(seed)
    keys = list(PARAM_RANGES.keys())
    # one stratified permutation per dimension
    cols = {}
    for k in keys:
        lo, hi = PARAM_RANGES[k]
        strata = [(i + rng.random()) / n for i in range(n)]
        rng.shuffle(strata)
        cols[k] = [lo + s * (hi - lo) for s in strata]
    return [{k: cols[k][i] for k in keys} for i in range(n)]


def build_stl(params: dict, out_path: str, scad="geery_glider.scad"):
    defs = list(itertools.chain.from_iterable(("-D", f"{k}={v}") for k, v in params.items()))
    cmd = ["openscad", "-o", out_path, *defs, scad]
    print("[sweep]", " ".join(cmd))
    # subprocess.run(cmd, check=True)   # uncomment when OpenSCAD is installed


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("-n", type=int, default=300, help="number of LHS samples")
    ap.add_argument("--out-dir", default="../data/stl")
    ap.add_argument("--seed", type=int, default=0)
    args = ap.parse_args()

    os.makedirs(args.out_dir, exist_ok=True)
    samples = latin_hypercube(args.n, args.seed)
    for i, p in enumerate(samples):
        build_stl(p, os.path.join(args.out_dir, f"case_{i:04d}.stl"))
    print(f"[sweep] queued {len(samples)} cases → {args.out_dir}")


if __name__ == "__main__":
    main()
