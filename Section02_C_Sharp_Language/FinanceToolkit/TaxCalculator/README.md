\# Lab 01: TaxCalculator — Class Libraries \& Modern C# Syntax



\## 1. Introduction \& C# Learning Objectives

In real-world software engineering, core business logic (such as tax computation, interest rates, or currency conversion) is rarely embedded directly inside the user interface layer (Console/Web). Instead, developers encapsulate these rules into reusable \*\*Class Libraries (`.dll`)\*\* that can be shared across multiple applications.



This lab covers foundational library design concepts in C#:

\* \*\*Multi-Project Solution Architecture:\*\* Decoupling business logic (`Class Library`) from the execution/testing entry point (`Console App`) via \*\*Project References\*\*.

\* \*\*Expression-Bodied Members (`=>`):\*\* Writing concise, single-expression methods without verbose block braces.

\* \*\*XML Documentation Comments (`///`):\*\* Authoring standardized API documentation so compilers and IntelliSense surface parameter descriptions directly to consumers.

\* \*\*Implicitly Typed Local Variables (`var`):\*\* Declaring local variables whose exact static types are inferred by the compiler at compile time.



\---



\## 2. Real-World Domain Application

This project implements a standardized tax calculation library (`TaxCalculator`), compiled into a dynamic-link library (`.dll`) so any downstream application (such as an accounting backend or a console test runner) can reference and invoke its calculation methods safely.



\---



\## 3. Challenge Breakdown \& Technical Explanations



\### Challenge 1: Encapsulating Business Logic into a Class Library (`.dll`)

\* \*\*Requirement:\*\* Create a `Class Library` project (without a `Main` entry point) containing `public static` methods for tax calculations.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* Compiling a Class Library produces a `.dll` (Dynamic Link Library) assembly rather than an executable `.exe`.

&#x20; \* The `public` access modifier exposes the class and its methods to external assemblies, while `static` allows callers to invoke methods directly via the class name (`TaxHelper.CalculateVat(...)`) without instantiating an object with `new`.



\### Challenge 2: Applying Expression-Bodied Methods \& XML Docs

\* \*\*Requirement:\*\* Simplify single-line calculation methods using expression-bodied syntax and document them with `<summary>`, `<param>`, and `<returns>` tags.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* Instead of writing `{ return amount \* rate; }`, C# allows the lambda-style `=>` syntax:

&#x20;   ```csharp

&#x20;   public static decimal CalculateVat(decimal amount, decimal rate = 0.1m) => amount \* rate;

&#x20;   ```

&#x20; \* Structured `///` XML comments enable IDE tooltips to display parameter contracts and return value descriptions automatically upon invocation.



\### Challenge 3: Linking Project References \& Using `var`

\* \*\*Requirement:\*\* Create a separate Console App, add a project reference to `TaxCalculator`, and store calculation results in variables declared with `var`.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* `var` is \*\*not\*\* dynamic typing (`dynamic`). The C# compiler infers the exact static type from the right-hand assignment expression at compile time, reducing verbosity while preserving 100% compile-time type safety.

