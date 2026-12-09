# Lab 03: HealthMonitor — Parameter Passing Mechanisms (`Value`, `in`, `out`, `ref`)

## 1. Introduction & C# Learning Objectives

By default in C#, all method arguments are passed **by value** (copying the data). However, in performance-critical **NexusCloud** monitoring routines where a single pass over rack telemetry must yield multiple results, C# provides three reference-passing modifiers: **`in`**, **`out`**, and **`ref`**.

This lab clarifies the memory semantics and compiler rules governing each mechanism:

* **Pass by Value (Default):** The method receives an independent copy of the argument; local mutations do not affect the caller's original variable.
* **`in` (Read-Only Reference):** Passes the memory address of the original variable to avoid copy overhead while enforcing compile-time immutability (`readonly`).
* **`out` (Output Reference):** Treats parameters as outbound data channels alongside `return`, enabling a single method call to return multiple values simultaneously.
* **`ref` (Read-Write Reference):** Establishes a bidirectional reference, allowing the method to read the initial value and directly mutate the caller's original memory slot.

---

## 2. NexusCloud Domain Role

`HealthMonitor` monitors NexusCloud data-center rack health: running sandbox CPU thermal calibrations, enforcing `240 V` rack voltage ceilings, scanning `1..100` server sensor readings in a single pass, and deducting peak load draw from UPS backup battery reserves.

---

## 3. Challenge Breakdown & Technical Explanations

### Challenge 1: Sandbox CPU Calibration via Pass by Value (`SimulateThermalOffsetByValue`)

* **Requirement:** Pass the live CPU baseline temperature (`25°C`) into a calibration test method that adds `15°C`, then verify that the caller's original variable remains unchanged.
* **C# Technical Explanation:** Without a reference modifier, the CLR allocates a separate stack slot and copies the value `25`. Executing `tempCelsius += 15` modifies only the local copy (`40°C`), leaving `baselineCpuTempCelsius` untouched at `25°C`.

### Challenge 2: Enforcing Rack Voltage Ceilings via `in` (`VerifyRackVoltageLimitReadOnly`)

* **Requirement:** Pass the rack's maximum voltage (`240 V`) using the `in` modifier and verify that attempting to reassign the parameter triggers a compiler error.
* **C# Technical Explanation:** The `in` modifier treats the parameter as `readonly` inside the method scope. Any attempt to overwrite it (`voltageLimit = 220`) is blocked immediately at compile time, preventing accidental mutation of critical hardware thresholds.

### Challenge 3: Single-Pass Multi-Metric Extraction via `out` (`ScanServerTelemetryStream`)

* **Requirement:** Scan server sensor readings `1..100` in **one single loop pass**, simultaneously returning four metrics: total samples, Channel-B even samples, overheat alerts (`>= 80°C`), and cumulative energy draw (`Wh`).
* **C# Technical Explanation:**
  * Standard `return` statements only return a single value. Using `out` parameters opens multiple outbound channels, avoiding the CPU overhead of running four separate loops.
  * **Mandatory Rules:** Callers do not need to initialize variables beforehand (and can use inline declarations like `out int totalSamples`), whereas the callee method **is strictly required to assign a value** to every `out` parameter before returning.

### Challenge 4: Direct UPS Battery Mutation via `ref` (`DrainUpsBatteryByRef`)

* **Requirement:** Initialize a UPS backup battery reserve (`5,000 mAh`), pass it by `ref` into a load-drain handler, and deduct `1,250 mAh` directly from the caller's variable.
* **C# Technical Explanation:** Unlike `out`, a variable passed with `ref` **must be initialized by the caller before invocation**, and the callee is not forced to overwrite it if validation guards (e.g., `loadDrawMah > 0`) prevent modification.
