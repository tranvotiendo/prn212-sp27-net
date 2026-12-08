\# Lab 02: ApiMetricsAnalyzer — Methods, Loop Accumulators \& Expected Value Verification



\## 1. Introduction \& C# Learning Objectives

When processing continuous streams of operational data (such as system logs or network traffic), separating action-executing routines (`void`) from value-returning computations (`return`) is critical for maintaining clean, testable code.



This lab reinforces core procedural and verification techniques in C#:

\* \*\*`void` vs. Value-Returning Methods:\*\* Distinguishing between procedures that emit output and pure functions that return computed results for downstream processing.

\* \*\*Loop Accumulator Pattern:\*\* Iterating sequentially through data ranges to aggregate counts (`count++`) and cumulative totals (`sum += x`).

\* \*\*Expected vs. Actual Verification (Unit Testing Mindset):\*\* Extracting test inputs into compile-time constants (`private const`) and computing expected values mathematically to validate actual loop execution results.

\* \*\*External Assembly Reuse (`.dll`) \& MSIL Inspection:\*\* Referencing pre-compiled `.dll` binaries and understanding how C# compiles into Microsoft Intermediate Language (MSIL).



\---



\## 2. Real-World Domain Application

This project simulates an \*\*API Traffic \& Latency Analyzer (`ApiMetricsAnalyzer`)\*\*. The system scans a sequential range of request IDs from `1` to `N`, filters requests routed to even-numbered nodes (`id % 2 == 0`), counts requests exceeding a latency threshold, and computes cumulative response latency.



\---



\## 3. Challenge Breakdown \& Technical Explanations



\### Challenge 1: Configuring Constants \& Automating Expected Values

\* \*\*Requirement:\*\* Define sample range limits and latency thresholds as class-level constants, and calculate expected totals programmatically using closed-form formulas rather than hardcoding magic numbers.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* The `const` keyword embeds values directly into the assembly's metadata at compile time, guaranteeing test parameters remain immutable during execution.

&#x20; \* Applying Gauss's summation formula $\\frac{n(n+1)}{2}$ to compute `ExpectedTotalLatency` automatically catches off-by-one loop boundary bugs (`<` vs. `<=`).



\### Challenge 2: Implementing Dedicated Accumulator Functions (`SumEvenIds`, `CountSlowRequests`)

\* \*\*Requirement:\*\* Write focused methods that accept input bounds, traverse a `for` loop using a local accumulator variable, and return the final result via `return`.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* Each method adheres to the \*\*Single Responsibility Principle\*\*: calculation methods return raw numeric values (`int`) without embedding `Console.WriteLine` calls inside, keeping the logic completely decoupled from console I/O.



\### Challenge 3: Verifying Actual vs. Expected Results

\* \*\*Requirement:\*\* In `Main`, invoke the accumulator methods, display side-by-side `Expected` vs. `Actual` outputs, and verify `PASS / FAIL` status.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* Establishes foundational automated verification habits: the program self-validates its algorithmic correctness at runtime without relying on manual mental arithmetic.

