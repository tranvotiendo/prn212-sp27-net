# Lab 02: NodeScanner — Methods, Loop Accumulators & Expected Value Verification

## 1. Introduction & C# Learning Objectives

When **NexusCloud** processes continuous streams of cluster batch jobs and worker node telemetry, separating action-executing routines (`void`) from value-returning computations (`return`) is critical for maintaining clean, testable code.

This lab reinforces core procedural and verification techniques in C#:

* **`void` vs. Value-Returning Methods:** Distinguishing between procedures that emit output and pure functions that return computed results for downstream processing.
* **Loop Accumulator Pattern:** Iterating sequentially through data ranges to aggregate counts (`count++`) and cumulative totals (`sum += x`).
* **Expected vs. Actual Verification (Unit Testing Mindset):** Extracting test inputs into compile-time constants (`private const`) and computing expected values mathematically to validate actual loop execution results.

---

## 2. NexusCloud Domain Role

`NodeScanner` scans sequential processing batches (`1..20`), filters even-numbered worker nodes (`id % 2 == 0`) for rolling maintenance, aggregates cumulative payload units (`1..100`), and verifies retry latency penalties.

---

## 3. Challenge Breakdown & Technical Explanations

### Challenge 1: Configuring Constants & Automating Expected Values

* **Requirement:** Define batch limits and retry thresholds as class-level constants, and calculate expected totals programmatically using closed-form formulas rather than hardcoding magic numbers.
* **C# Technical Explanation:**
  * The `const` keyword embeds values directly into the assembly's metadata at compile time, guaranteeing test parameters remain immutable during execution.
  * Applying Gauss's summation formula $\frac{n(n+1)}{2}$ to compute `ExpectedSequentialPayload` automatically catches off-by-one loop boundary bugs (`<` vs. `<=`).

### Challenge 2: Implementing Dedicated Accumulator Functions

* **Requirement:** Write focused methods (`PrintBatchSequence`, `PrintEvenWorkerNodes`, `CalculateTotalSequentialPayload`, `SumEvenRetryPenalties`) using `for` loops and local accumulators.
* **C# Technical Explanation:**
  * `SumEvenRetryPenalties` adheres to the **Single Responsibility Principle**: it returns a raw numeric value (`int`) without embedding `Console.WriteLine` inside, keeping calculation logic decoupled from console I/O.

### Challenge 3: Verifying Actual vs. Expected Results

* **Requirement:** In `Main`, invoke the accumulator methods, display side-by-side `Expected` vs. `Actual` outputs, and verify `Passed / Match` status.
* **C# Technical Explanation:**
  * Establishes foundational automated verification habits: the program self-validates its algorithmic correctness at runtime without relying on manual mental arithmetic.
