# NeuroNemo — Developer Setup

## 1. Open the Unity project

- **Unity version:** 2022.3 LTS (see `ProjectSettings/ProjectVersion.txt`). Opening with a
  newer editor is fine — Unity will offer to upgrade. If you change the target, also revisit
  the package versions in `Packages/manifest.json`.
- Open Unity Hub ▸ Add ▸ select this repo folder.
- On first open, Unity imports packages and **generates all `.meta` files** for the assets we
  committed. Commit those generated `.meta` files afterward (the `.gitignore` keeps `.meta`
  for tracked assets).

### Packages
`Packages/manifest.json` pins the dependencies. The two that matter most early:
- **com.unity.ml-agents** — drives the `NeuroNemo.AI` assembly. When present, the scripting
  define `NEURONEMO_MLAGENTS` activates the full `AgentController` (an ML-Agents `Agent`).
  Without it, `AgentController` falls back to a harmless stub so the project still compiles.
- **ROS-TCP-Connector** — *not* in the manifest yet (it installs via git URL). Add when ROS2
  work begins:
  `Window ▸ Package Manager ▸ + ▸ Add package from git URL`:
  ```
  https://github.com/Unity-Technologies/ROS-TCP-Connector.git?path=/com.unity.robotics.ros-tcp-connector
  ```

## 2. Create the core assets (one-time, in the Editor)

The C# classes are committed, but ScriptableObject `.asset` instances must be created in
Unity so they get proper GUIDs:

1. **Coefficient table:** Assets ▸ Create ▸ NeuroNemo ▸ Coefficient Table → save as
   `Assets/VehicleProfiles/GeeryGlider_v1_Coeffs.asset`. Leave default analytic values until
   the CFD pipeline produces real tables.
2. **Vehicle profile:** Assets ▸ Create ▸ NeuroNemo ▸ Vehicle Profile → save as
   `Assets/VehicleProfiles/GeeryGlider_v1.asset`. Assign the coefficient table to it.

## 3. Build a test glider GameObject

1. Empty GameObject "GeeryGlider" → add `Rigidbody` (disable gravity; buoyancy/weight are
   handled by `BuoyancyController`).
2. Add components: `HydroForces`, `BuoyancyController`, `YawController`, `GliderVehicle`,
   `DepthSensor`, `DemoRecorder`.
3. Add a `HumanControlSource` (or `AgentController`) and drag it into
   `GliderVehicle.controlSourceBehaviour`.
4. Assign the `VehicleProfile` to `HydroForces`, `BuoyancyController`, `YawController`,
   `GliderVehicle`.
5. (Optional) Add a `CurrentField` to the scene and assign it on `HydroForces`.

Press Play and drive with W/S (buoyancy) and A/D (yaw).

## 4. Python side (training & CFD)

```bash
cd Training
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt   # torch, mlagents, numpy, etc. (TODO: pin)
```

- **RL:** `Training/rl/configs/glider_ppo.yaml` is the ML-Agents trainer config.
  Run: `mlagents-learn rl/configs/glider_ppo.yaml --run-id=glider_ppo_001`
- **Behavioral cloning:** `Training/bc/trainer.py` consumes demo JSONL/NPZ from
  `{persistentDataPath}/demos/`. Exports an ONNX checkpoint for warm-starting RL.
- **CFD:** `CFD/geometry/geery_glider.scad` is the parametric body (9 Eureka params).
  `CFD/geometry/sweep_params.py` generates a Latin-Hypercube sample and batch-builds STL.

## 5. Architecture reference

Full design lives in the Dropbox docs folder (not committed here):
`AquaFrontierTech/Product Development/NeuroNemo/nueronemo_architecture.txt`
