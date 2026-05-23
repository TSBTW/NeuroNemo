# NeuroNemo

> A glider training system: simulation/model, glider customization, and AI training through the gamification of citizen science.

**AUV Glider Simulation, Game & AI Trainer (Unity)**

NeuroNemo is a Unity-based simulator, game, and AI trainer for autonomous underwater glider control. It serves three roles simultaneously:

- **Game** — an accessible reef-exploration experience for players of all ages
- **Simulator** — physically grounded AUV glider simulation (Geery Glider and compatible AUVs)
- **Trainer** — generates trained AI pilot policies and computer-vision models for deployment to real hardware via [NAYA](#related-projects)

Human play is harvested as demonstration data for imitation learning (behavioral cloning → RL fine-tuning), and every in-game species identification produces a labeled CV training sample.

## Related Projects

NeuroNemo is one of three platforms sharing a single hydrodynamic source of truth:

| Project | Role |
|---|---|
| **Eureka Glider Studio** | Web STEM platform where users design, print, and physically test parametric gliders. Real test data validates NeuroNemo's physics. |
| **NeuroNemo** (this repo) | Unity sim/game/trainer. Humans play, AI trains, CFD characterizes the design space. |
| **NAYA** | Conversational robotics engineering system. Receives trained policies and deploys them to the real Geery Glider. |

The three connect through a shared 9-parameter glider design family and a common CFD surrogate model.

## Architecture

The full architecture lives in the design-doc folder (Dropbox), not in this repo:
`AquaFrontierTech/Product Development/NeuroNemo/nueronemo_architecture.txt`

Key pipelines:
- **Lingbot digital twins** — real reef captures become Unity training environments
- **Imitation learning** — human demos → behavioral cloning → RL fine-tuning → ONNX policy
- **CFD pipeline** — OpenSCAD geometry → OpenFOAM/VSPAERO → surrogate model → Unity coefficient tables
- **NAYA export** — versioned policy packages deployed to Jetson on real hardware
- **Gazebo bridge** — ROS2 sim-to-sim validation before hardware deployment

## Repository Layout

```
Assets/          Unity project (scripts, scenes, prefabs, vehicle profiles)
Training/        Python: RL (ML-Agents), behavioral cloning, CV training
CFD/             OpenSCAD geometry, Blender pipeline, OpenFOAM/VSPAERO, surrogate
Lingbot/         Real-site capture → Unity ingestion
NAYA/            Policy export packaging + upload
Tools/           Labeling UI, converters
Docs/            In-repo developer docs
```

## Status

Early scaffolding. See the architecture doc for the MVP → v1 → v2 roadmap.
