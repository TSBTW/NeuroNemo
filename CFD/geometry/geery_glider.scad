// ============================================================================
// Geery Glider — canonical parametric body (OpenSCAD)
// ----------------------------------------------------------------------------
// The 9 parameters below are the SAME design key used by Eureka Glider Studio
// and NeuroNemo's VehicleProfile. One source of geometry feeds:
//   - Eureka STL/3MF download (kids print & test)
//   - NeuroNemo Unity mesh (via Blender cleanup)
//   - CFD meshing (OpenFOAM / VSPAERO)
//
// Run headless to batch-generate the CFD sweep:
//   openscad -o out.stl -D 'body_width=0.30' -D 'body_length=0.42' ... geery_glider.scad
//
// NOTE: This is an oblate INVERTED LIFTING BODY, not a torpedo (Architecture §4.2).
// The body is wide and flattened; the wings are thin swept hydrofoils.
// This file is a structured stub — refine the profile math against the real shape.
// ============================================================================

// ---- The 9 Eureka parameters ----
body_width          = 0.30;  // A-B Width (m)
body_length         = 0.42;  // C-D Length (m)
nose_fullness       = 0.5;   // [0..1] body side plane
max_thickness       = 0.35;  // [0..1] fraction of length where body is thickest
tail_taper          = 0.6;   // [0..1] body side plane
body_camber         = -0.2;  // [-1..1] inverted camber (negative = downforce)
wing_span           = 0.34;  // Wing Width (m), per side
wing_upper_curve    = 0.1;   // [-1..1]
wing_lower_curve    = -0.1;  // [-1..1]

// ---- Derived ----
body_height = body_width * max_thickness;   // oblate: flat, wide cross-section
$fn = 96;

module body() {
    // Oblate ellipsoid scaled along length; camber shifts the vertical profile.
    // TODO: replace with a lofted NACA-style inverted section for fidelity.
    translate([0, 0, body_camber * body_height * 0.5])
        resize([body_width, body_height, body_length])
            sphere(d = 1);
}

module wing(side = 1) {
    // Thin swept hydrofoil plate. side = +1 (right) / -1 (left).
    // TODO: apply wing_upper_curve / wing_lower_curve as a cambered section loft.
    wing_chord = body_length * 0.45;
    wing_thick = wing_chord * 0.06;
    translate([side * body_width * 0.5, 0, 0])
        rotate([0, 0, side * -8])  // slight dihedral/sweep placeholder
            resize([wing_span, wing_thick, wing_chord])
                scale([1, 1, 1])
                    sphere(d = 1);
}

module tail_fin() {
    fin_h = body_height * 1.4;
    fin_c = body_length * 0.18;
    translate([0, body_height * 0.4, -body_length * 0.45])
        resize([fin_c * 0.08, fin_h, fin_c])
            sphere(d = 1);
}

module geery_glider() {
    union() {
        body();
        wing(+1);
        wing(-1);
        tail_fin();
    }
}

geery_glider();
