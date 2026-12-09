# Lab 01: CloudBilling & BillingApp — Class Libraries & Modern C# Syntax

## 1. Introduction & C# Learning Objectives

In **NexusCloud**, core business rules (such as server billing, enterprise discounts, and fee calculation) are decoupled from the console interface. Developers encapsulate these rules into reusable **Class Libraries (`.dll`)** that can be shared across multiple applications.

This lab covers foundational library design concepts in C#:

* **Multi-Project Solution Architecture:** Decoupling business logic (`CloudBilling` Class Library) from the execution entry point (`BillingApp` Console App) via **Project References**.
* **Expression-Bodied Members (`=>`):** Writing concise, single-expression methods without verbose block braces.
* **XML Documentation Comments (`///`):** Authoring standardized API documentation so compilers and IntelliSense surface parameter descriptions directly to consumers.
* **Implicitly Typed Local Variables (`var`):** Declaring local variables whose exact static types are inferred by the compiler at compile time.

---

## 2. NexusCloud Domain Role

`CloudBilling` implements NexusCloud's server billing helper (`ServerBillingHelper`), while `BillingApp` references it to display billing policies and compute net monthly server fees for standard and enterprise tiers.

---

## 3. Challenge Breakdown & Technical Explanations

### Challenge 1: Encapsulating Business Logic into `CloudBilling` (`.dll`)

* **Requirement:** Create a library helper (`ServerBillingHelper`) containing `public static` methods for NexusCloud server fee calculations.
* **C# Technical Explanation:**
  * The `public` access modifier exposes the class and its methods to external assemblies, while `static` allows callers to invoke methods directly via the class name (`ServerBillingHelper.CalculateNetMonthlyFee(...)`) without instantiating an object with `new`.

### Challenge 2: Applying Expression-Bodied Methods & XML Docs

* **Requirement:** Simplify single-line calculation methods using expression-bodied syntax and document them with `<summary>`, `<param>`, and `<returns>` tags.
* **C# Technical Explanation:**
  * Instead of writing `{ return baseFee * (1 - discountRate); }`, C# allows the lambda-style `=>` syntax:

    ```csharp
    public static double CalculateNetMonthlyFee(double baseFee, double discountRate) =>
        baseFee * (1 - discountRate);
    ```

  * Structured `///` XML comments enable IDE tooltips to display parameter contracts and return value descriptions automatically upon invocation.

### Challenge 3: Linking Project References & Using `var`

* **Requirement:** Create a separate Console App (`BillingApp`), add a project reference to `CloudBilling`, and store calculation results in variables declared with `var`.
* **C# Technical Explanation:**
  * `var` is **not** dynamic typing (`dynamic`). The C# compiler infers the exact static type from the right-hand assignment expression at compile time, reducing verbosity while preserving 100% compile-time type safety.
