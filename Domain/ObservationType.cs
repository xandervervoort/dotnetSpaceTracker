namespace SpaceSystem.BL.Domain;

public enum ObservationType
{
    IMAGING = 1,        // Photos or visual imaging
    SPECTROSCOPY,   // Analysis of light spectra
    RADAR,          // Radar mapping or measurements
    TELEMETRY,      // Technical/operational data collection
    MAGNETOMETRY,   // Magnetic field measurements
    GRAVIMETRY,     // Gravity field measurements
    ATMOSPHERIC,    // Atmosphere composition or dynamics
    THERMAL,        // Heat/infrared observations
    OTHER         // Catch‑all for anything not categorized
}