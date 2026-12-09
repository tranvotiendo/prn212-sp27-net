# Lab 06: ClusterRegistry — Reference Memory & Null Operators (`?.`, `??`, `? :`)

## 1. Introduction & C# Learning Objectives

In **NexusCloud**, querying a cluster registry for server nodes may return `null` when a node is offline or not yet provisioned. Understanding Stack vs. Heap memory alongside C#'s null-safety operators prevents `NullReferenceException` crashes in production.

This lab covers six progressive versions (`V1`–`V6`):

* **V1 — Unassigned vs. Null Reference:** Compile-time error (`CS0165`) on unassigned locals vs. `null` pointing to `0x00`.
* **V2 — Safe Null Guards & Null-Conditional (`?.`):** Using `is null` checks and `pendingNode?.ShowNodeInfo()` to skip invocation safely.
* **V3 — Value Type vs. Shared Heap Aliasing:** Contrasting independent Stack copies (`vCPUs A` vs. `vCPUs B`) against two references pointing to the same `ServerNode` Heap object, plus detaching one alias with `null!`.
* **V4 & V5 — Null-Coalescing (`??`):** Supplying a fallback `ServerNode` when `null`, while preserving the original instance when non-null.
* **V6 — Ternary Conditional (`? :`):** Comparing explicit conditional expressions on both Value Types and Reference Types against `??`.

---

## 2. NexusCloud Domain Role

`ClusterRegistry` manages `ServerNode` records across NexusCloud regions (`HCMC-Edge-01`, `SG-Backup-01`, `JP-Core-01`, `US-West-02`), demonstrating safe fallback and aliasing behavior when registry lookups return `null`.
