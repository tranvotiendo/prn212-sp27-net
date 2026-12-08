\# Lab 03: SmartGridTelemetryPasser — Parameter Passing Mechanisms (`Value`, `in`, `out`, `ref`)



\## 1. Introduction \& C# Learning Objectives

By default in C#, all method arguments are passed \*\*by value\*\* (copying the data). However, in performance-critical systems or scenarios where a single pass over a dataset must yield multiple results, C# provides three reference-passing modifiers: \*\*`in`\*\*, \*\*`out`\*\*, and \*\*`ref`\*\*.



This lab clarifies the memory semantics and compiler rules governing each mechanism:

\* \*\*Pass by Value (Default):\*\* The method receives an independent copy of the argument; local mutations do not affect the caller's original variable.

\* \*\*`in` (Read-Only Reference):\*\* Passes the memory address of the original variable to avoid copy overhead while enforcing compile-time immutability (`readonly`).

\* \*\*`out` (Output Reference):\*\* Treats parameters as outbound data channels alongside `return`, enabling a single method call to return multiple values simultaneously.

\* \*\*`ref` (Read-Write Reference):\*\* Establishes a bidirectional reference, allowing the method to read the initial value and directly mutate the caller's original memory slot.



\---



\## 2. Real-World Domain Application

This project simulates an \*\*IoT Sensor \& Smart Grid Telemetry System (`SmartGridTelemetryPasser`)\*\*, where substations run sandbox temperature calibrations, enforce hardware voltage ceilings, scan incoming sensor streams in a single pass to extract multiple SLA metrics, and deduct peak load drain directly from backup battery reserves.



\---



\## 3. Challenge Breakdown \& Technical Explanations



\### Challenge 1: Sandbox Calibration via Pass by Value (`SimulateCalibrationOffsetByValue`)

\* \*\*Requirement:\*\* Pass the live baseline temperature (`25°C`) into a calibration test method that adds `15°C`, then verify that the caller's original variable remains unchanged.

\* \*\*C# Technical Explanation:\*\* Without a reference modifier, the CLR allocates a separate stack slot and copies the value `25`. Executing `tempCelsius += 15` modifies only the local copy (`40`), leaving `baselineTempCelsius` untouched at `25`.



\### Challenge 2: Enforcing Hardware Ceilings via `in` (`VerifyGridVoltageLimitReadOnly`)

\* \*\*Requirement:\*\* Pass the substation's maximum voltage (`240V`) using the `in` modifier and verify that attempting to reassign the parameter triggers a compiler error.

\* \*\*C# Technical Explanation:\*\* The `in` modifier treats the parameter as `readonly` inside the method scope. Any attempt to overwrite it (`voltageLimit = 220`) is blocked immediately at compile time, preventing accidental mutation of critical hardware thresholds.



\### Challenge 3: Single-Pass Multi-Metric Extraction via `out` (`ScanTelemetryStream`)

\* \*\*Requirement:\*\* Scan sensor readings `1..100` in \*\*one single loop pass\*\*, simultaneously returning four metrics: total samples, even-channel samples, overheat alerts (`>= 80°C`), and cumulative energy draw (`Wh`).

\* \*\*C# Technical Explanation:\*\*

&#x20; \* Standard `return` statements only return a single value. Using `out` parameters opens multiple outbound channels, avoiding the CPU overhead of running four separate loops.

&#x20; \* \*\*Mandatory Rules:\*\* Callers do not need to initialize variables beforehand (and can use inline declarations like `out int totalSamples`), whereas the callee method \*\*is strictly required to assign a value\*\* to every `out` parameter before returning.



\### Challenge 4: Direct State Mutation via `ref` (`DrainBackupBatteryByRef`)

\* \*\*Requirement:\*\* Initialize a backup battery reserve (`5000 mAh`), pass it by `ref` into a load-drain handler, and deduct `1250 mAh` directly from the caller's variable.

\* \*\*C# Technical Explanation:\*\* Unlike `out`, a variable passed with `ref` \*\*must be initialized by the caller before invocation\*\*, and the callee is not forced to overwrite it if validation guards (e.g., `loadDrawMah > 0`) prevent modification.

