# .NET Software Engineer Interview Prep Plan (2-Day Intensive)

## Strategy
Since we only have two days, we will focus on **Depth over Breadth** and **"Why" over "How"**. Most interviewers for this role look for understanding of *trade-offs* and *internals*.

---

## Day 1: Core Fundamentals, Databases & Data Access

### Session 1: OOP & C# Deep Dive (Scenario-Driven)
*Focus: Applying OOP principles to real problems, Memory Management, Async/Await.*
- **Core OOP**: SOLID principles in practice (not just definition), Composition vs Inheritance.
- **C# Internals**: Value types vs Reference types (Stack/Heap), Garbage Collection generations.
- **Async Pattern**: State machines, Deadlocks, Task vs Thread.

### Session 2: Database Basics & Optimization
*Focus: SQL Server internals and EF Core efficiency.*
- **ACID Properties**: Isolation levels (Read Committed, Snapshot, etc.).
- **Indexing**: Clustered vs Non-Clustered, execution plans, SARGable queries.
- **EF Core**: `IQueryable` vs `IEnumerable`, N+1 problem, Tracking vs NoTracking.

---

## Day 2: Architecture, Scenarios & Cloud

### Session 3: System Design & Architecture Scenarios
*Focus: Designing scalable and maintainable systems.*
- **API Design**: REST maturity, Idempotency, Versioning.
- **Dependency Injection**: Lifetimes (Scoped, Singleton, Transient) and Captive Dependencies.
- **Resilience**: Redis caching strategies, Circuit Breakers (Polly).

### Session 4: Cloud (Azure) & DevOps
*Focus: Modern deployment and cloud-native patterns.*
- **Compute**: App Service vs Functions vs Container Apps.
- **Messaging**: Service Bus vs Event Grid vs Queue Storage.
- **CI/CD**: Docker basics, Build pipelines.

---

## Practice Tracker

- [ ] Session 1: OOP & C#
- [ ] Session 2: Databases
- [ ] Session 3: Architecture
- [ ] Session 4: Cloud

## How to use this guide
I will act as your interviewer. We will pick a session, I will ask you a scenario-based question, you answer, and then I will critique it and deepen the complexity.
