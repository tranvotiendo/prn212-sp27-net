\# Lab 04: NullableEmployee — C# Class/Object Architecture \& `in` Modifier with Reference Types



\## 1. Introduction \& C# Learning Objectives

Before diving into null-safety features (`Nullable Types`, `?.`, `??`), developers must master how C# structures namespaces, designs classes, allocates objects on the managed Heap, and applies reference modifiers to object variables.



This lab covers foundational object-oriented programming (OOP) conventions in C#:

\* \*\*Namespace \& File Organization:\*\* Separating each `class` into its own dedicated `.cs` file within a shared `namespace` for clarity and maintainability.

\* \*\*Microsoft C# Naming Conventions:\*\* Prefixing private instance fields with an underscore (`\_camelCase`) to distinguish them cleanly from local variables and parameters (`camelCase`), eliminating redundant `this.` qualifiers.

\* \*\*Anatomy of a Class (Class Members):\*\* Distinguishing between \*\*Fields\*\* (Instance vs. Static variables), \*\*Constructors\*\*, \*\*Methods\*\*, and \*\*Local Variables\*\*.

\* \*\*C# vs. Java OOP Syntax:\*\* Using the colon operator (`:`) for both inheritance (`extends`) and interface implementation (`implements`), and `base` in place of `super`.



\---



\## 2. Real-World Domain Application

This project models a corporate \*\*Employee Record (`Employee`)\*\* as the structural baseline for upcoming nullable data scenarios. The `Employee` class encapsulates core identity and compensation fields (`\_employeeId`, `\_fullName`, `\_birthYear`, `\_baseSalary`), initializes instances via a constructor, and exposes methods to update salaries and display profiles.



\---



\## 3. Challenge Breakdown \& Technical Explanations



\### Challenge 1: Designing the `Employee` Class Following C# Standards

\* \*\*Requirement:\*\* Place `Employee.cs` in its own file under `namespace NullableEmployee`, declare `private` fields using `\_camelCase`, and implement a parameterized constructor alongside `UpdateBaseSalary` and `ShowProfile`.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* Because the field is named `\_baseSalary` and the constructor parameter is `baseSalary`, the assignment `\_baseSalary = baseSalary;` has zero naming collision, avoiding verbose `this.baseSalary = baseSalary;` boilerplate.

&#x20; \* Uses string interpolation with format specifiers (`$"... {\_baseSalary:N2}"`) to format currency values directly within output strings.



\### Challenge 2: Heap Object Instantiation with `new` (`CreateEmployeeObject`)

\* \*\*Requirement:\*\* Instantiate an `Employee` object (`emp`) using the `new` operator and display its profile.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* The variable `emp` resides on the \*\*Stack\*\* as a reference holding the memory address of the actual `Employee` object allocated on the \*\*Managed Heap\*\* by the `new` operator.



\### Challenge 3: Solving the `in` Modifier Challenge with Reference Types (`ProcessEmployeeWithInModifier`)

\* \*\*Requirement:\*\* Pass the `emp` object into a method via `in Employee targetEmp` and verify which operations are blocked vs. permitted by the compiler.

\* \*\*C# Technical Explanation:\*\*

&#x20; \* \*\*Blocked Operation (Compile-Time Error):\*\* Reassigning the reference variable itself (`targetEmp = new Employee(...)`). Because `in` marks `targetEmp` as `readonly`, the reference cannot be repointed to a different Heap object.

&#x20; \* \*\*Permitted Operation:\*\* Calling mutator methods on the object (`targetEmp.UpdateBaseSalary(2100.00)`). The `in` modifier freezes \*\*the reference pointer itself\*\*, not the internal state of the underlying object stored on the Heap.

