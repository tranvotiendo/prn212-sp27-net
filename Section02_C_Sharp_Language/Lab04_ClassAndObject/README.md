# Lab 04: StaffManager — C# Class/Object Architecture & `in` Modifier with Reference Types

## 1. Introduction & C# Learning Objectives

Before diving into null-safety features (`Nullable Types`, `?.`, `??`), developers must master how C# structures namespaces, designs classes, allocates objects on the managed Heap, and applies reference modifiers to object variables.

This lab covers foundational object-oriented programming (OOP) conventions in C#:

* **Namespace & File Organization:** Separating each `class` into its own dedicated `.cs` file within a shared `namespace` (`StaffManager`) for clarity and maintainability.
* **Microsoft C# Naming Conventions:** Prefixing private instance fields with an underscore (`_camelCase`) to distinguish them cleanly from local variables and parameters (`camelCase`), eliminating redundant `this.` qualifiers.
* **Anatomy of a Class (Class Members):** Distinguishing between **Fields**, **Constructors**, and **Methods**.

---

## 2. NexusCloud Domain Role

`StaffManager` models NexusCloud operations engineers (`Engineer`) — encapsulating identity and compensation fields (`_engineerId`, `_fullName`, `_joinYear`, `_baseSalary`), instantiating engineer records on the Heap, and updating base salaries safely.

---

## 3. Challenge Breakdown & Technical Explanations

### Challenge 1: Designing the `Engineer` Class Following C# Standards

* **Requirement:** Place `Engineer.cs` in its own file under `namespace StaffManager`, declare `private` fields using `_camelCase`, and implement a parameterized constructor alongside `UpdateBaseSalary` and `ShowProfile`.
* **C# Technical Explanation:**
  * Because the field is named `_baseSalary` and the constructor parameter is `baseSalary`, the assignment `_baseSalary = baseSalary;` has zero naming collision, avoiding verbose `this.baseSalary = baseSalary;` boilerplate.
  * Uses string interpolation with format specifiers (`$"${_baseSalary:N2}"`) to format currency values directly within output strings.

### Challenge 2: Heap Object Instantiation with `new`

* **Requirement:** Instantiate an `Engineer` object (`engineer`) using the `new` operator and display its profile.
* **C# Technical Explanation:**
  * The variable `engineer` resides on the **Stack** as a reference holding the memory address of the actual `Engineer` object allocated on the **Managed Heap** by the `new` operator.

### Challenge 3: Solving the `in` Modifier Challenge with Reference Types (`ProcessEngineerWithInModifier`)

* **Requirement:** Pass the `engineer` object into a method via `in Engineer targetEngineer` and verify which operations are blocked vs. permitted by the compiler.
* **C# Technical Explanation:**
  * **Blocked Operation (Compile-Time Error):** Reassigning the reference variable itself (`targetEngineer = new Engineer(...)`). Because `in` marks `targetEngineer` as `readonly`, the reference cannot be repointed to a different Heap object.
  * **Permitted Operation:** Calling mutator methods on the object (`targetEngineer.UpdateBaseSalary(2100.00)`). The `in` modifier freezes **the reference pointer itself**, not the internal state of the underlying object stored on the Heap.
