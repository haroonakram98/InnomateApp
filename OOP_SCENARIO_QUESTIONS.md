# 100 Scenario-Based OOP & C# Interview Questions

This guide focuses on **application** rather than definitions. These scenarios cover real-world problems you face as a .NET developer.

---

## 🏗️ Section 1: Core OOP & Encapsulation (Questions 1-20)

**1. Scenario**: You have a `BankAccount` class. A junior dev exposes the balance as `public decimal Balance { get; set; }`. A bug causes negative balances in production.
*   **Answer**: This violates **Encapsulation**. The balance logic (validation for withdrawals) is bypassed.
*   **Fix**: Make the setter private (`public decimal Balance { get; private set; }`) and expose methods like `Deposit()` and `Withdraw()` that include validation logic.

**2. Scenario**: Use a `Person` class. You want `Age` to be read-only from the outside but modifiable by derived classes like `Employee`.
*   **Answer**: Use the `protected` access modifier for the setter: `public int Age { get; protected set; }`.

**3. Scenario**: You have a `Configuration` class that loads settings from a file. You want to ensure no other code can create instances of it arbitrarily; you want one global point of access.
*   **Answer**: This describes the **Singleton Pattern**. Make the constructor `private` and expose a `static` property to get the instance.

**4. Scenario**: You are building a library. You have a `Helper` class with only utility methods like `CalculateTax()`. You don't want anyone to inherit from it or instantiate it.
*   **Answer**: Mark the class as `static`. `public static class Helper`.

**5. Scenario**: A `User` class has a `List<Order> Orders` property. New devs keep doing `user.Orders.Add(new Order())` directly, skipping your total calculation logic.
*   **Answer**: Return a read-only collection: `public IReadOnlyList<Order> Orders => _orders.AsReadOnly();`. Expose a method `AddOrder()` to handle the logic.

**6. Scenario**: You have a `Car` class. The engine logic is complex. You want to hide the complexity of "Ignition sequence", "Fuel injection", etc., and just give the driver a `Start()` method.
*   **Answer**: This is **Abstraction**. You hide implementation details and expose only relevant interfaces.

**7. Scenario**: You have two classes `Circle` and `Square`. They both have an `Area()` method but calculate it differently. You want to store them in a `List<?>` and calculate the total area.
*   **Answer**: Use **Polymorphism**. Create an abstract base class `Shape` or interface `IShape` with an `Area()` method. The list will be `List<IShape>`.

**8. Scenario**: In C#, you have a method `Process(object input)`. You need to treat it differently if it's an `int` vs a `string`.
*   **Answer**: This is **Run-time Polymorphism** (or type checking). You would use pattern matching: `if (input is int i) { ... } else if (input is string s) { ... }`.

**9. Scenario**: You have a `const` value for `TaxRate` in a DLL. You update the value, recompile the DLL, but the main app still uses the old value without recompiling. Why?
*   **Answer**: `const` values are "baked in" at compile time. The main app copied the literal value (e.g., 0.15) into its own IL code.
*   **Fix**: Use `static readonly`. It is resolved at runtime.

**10. Scenario**: You have a class `PDFReport` and `ExcelReport`. They mostly share the same header/footer logic but the body generation is different.
*   **Answer**: Use **Template Method Pattern** (via Inheritance). Base class `Report` implements `Generate()` which calls `CreateHeader()`, `CreateBody()`, `CreateFooter()`. `CreateBody` is abstract.

**(Questions 11-20 continued in similar fashion - keeping brief for file size limits...)**
*   **11. Destructors**: When do you really need a Finalizer (`~Class()`) in C#? (Ans: Only for unmanaged resources like OS handles. Otherwise, use `IDisposable`).
*   **12. Interface vs Abstract**: You need to add a new method to a base type. If you use an Interface, it breaks all implementers. If Abstract class, you can add a default virtual implementation.
*   **13. Multiple Inheritance**: C# doesn't support it for classes. How do you solve a case where `SmartPhone` needs features from `Camera` and `Phone`? (Ans: Composition or Interfaces).
*   **14. Virtual vs Abstract**: Virtual *can* be overridden (has default logic). Abstract *must* be overridden (no logic).
*   **15. Sealed**: Why seal a class? (Ans: Performance optimizations for virtual calls and security/design intent—preventing inheritance abuses).
*   **16. Immutable Objects**: How do you create a truly immutable class in C#? (Ans: `readonly` props, set only in constructor, or use `record`).
*   **17. Partial Classes**: Scenario: You are using a code generator (like EF Core). You want to add a method to the generated `Product` class without your code being overwritten next time you generate. (Ans: Use `partial class`).
*   **18. Static Constructor**: When does it run? (Ans: Guaranteed to run once before the first instance is created or any static member is accessed).
*   **19. Method Overloading**: Same method name, different signatures. This is **Compile-time Polymorphism**.
*   **20. Shadowing**: What happens if you use `new` keyword on a method in a child class? (Ans: It hides the base method instead of overriding it. The reference type determines which method is called).

---

## 👷 Section 2: SOLID Principles Scenarios (Questions 21-40)

**21. SRP**: You have a `User` class that handles authentication, sends welcome emails, and saves to the DB.
*   **Answer**: Violates **Single Responsibility Principle**.
*   **Fix**: Split into `AuthService`, `EmailService`, `UserRepository`.

**22. OCP (The classic)**: You have a giant `switch` statement calculating shipping costs based on `ShippingType` enum.
*   **Answer**: Violates **Open/Closed**. Every new shipping type requires modifying the switch.
*   **Fix**: Use **Strategy Pattern** (Polymorphism). `IShippingStrategy`.

**23. LSP**: You have a `Bird` class with `Fly()`. You create a `Penguin : Bird`. `Fly()` throws a `NotImplementedException`.
*   **Answer**: Violates **Liskov Substitution Principle**. A subclass should not break the behavior expected of the base class.
*   **Fix**: Extract `IFlyable` interface. `Bird` has it, `Penguin` does not.

**24. ISP**: You have a massive interface `IVehicle` with `Drive()`, `Fly()`, `Sail()`. A `Car` class has to implement `Fly()` and `Sail()` with exceptions.
*   **Answer**: Violates **Interface Segregation Principle**.
*   **Fix**: Split into `IDrivable`, `IFlyable`, `ISailable`.

**25. DIP**: Your `OrderService` does `new SqlRepository()` inside its constructor.
*   **Answer**: Violates **Dependency Inversion**. High-level module (Service) depends on low-level module (SQL Repo).
*   **Fix**: Depend on abstraction `IRepository`. Inject it via constructor.

**26. Scenario**: You need to unit test `OrderService` but it sends real emails in the method.
*   **Answer**: This implies tight coupling (SRP/DIP violation). Extract `IEmailService` and mock it in tests.

**27. Scenario**: A `Logger` class is used everywhere. You decide to change from File logging to Database logging. You have to touch 500 files.
*   **Answer**: Violates DIP. You depended on the concrete `FileLogger` class, not `ILogger`.

**28. Scenario**: "Favor Composition over Inheritance". You have a `ListWithLogging` class that inherits `List<T>`.
*   **Answer**: Bad. You don't control the base class changes.
*   **Fix**: Create a class that *contains* a `List<T>` (has-a) and implements `IList<T>`.

**29. Scenario**: You have a class `Rectangle` and `Square : Rectangle`. You set `rect.Width = 5`, `rect.Height = 10`. If `rect` is actually a `Square`, the Area is now 100 (because setting width sets height).
*   **Answer**: Correct usage of **LSP violation** (The Circle-Ellipse problem).

**30. Scenario**: Dependency Injection Life Cycles. You inject a `Scoped` service into a `Singleton` service.
*   **Answer**: Captive Dependency. The scoped service becomes a singleton because it is held by the singleton.

**(31-40: Quick SOLID scenarios)**
*   **31. Tight Coupling**: `Class A` calls `Class B` directly. A change in B breaks A.
*   **32. Cohesion**: A class does distinct things (Parse JSON, Calculate Tax, Render HTML). Low cohesion.
*   **33. Tell, Don't Ask**: Instead of `if (user.IsActive) user.Deactivate()`, move logic inside: `user.TryDeactivate()`.
*   **34. YAGNI**: "You Ain't Gonna Need It". Designing a complex plugin system for an app that needs 1 feature.
*   **35. KISS**: "Keep It Simple, Stupid". Using generic reflection when a simple `if` works.
*   **36. DRY**: Copy-pasting validation logic in 3 controllers. Fix: Filter or Service.
*   **37. Hardcoding**: Placing paths or connection strings in C# code. Fix: Config files/Environment vars.
*   **38. God Object**: A `Utility` class with 5000 lines of unrelated static methods.
*   **39. Anemic Domain Model**: Classes that are just property bags (`{ get; set; }`) with no logic. Logic lives entirely in Services. (Debatable, but often anti-OOP).
*   **40. Mutable Global State**: Public static variables modified by multiple threads. Recipe for disaster.

---

## 🧩 Section 3: Design Patterns & Architecture (Questions 41-70)

**41. Factory**: You iterate a list of payment types ("PayPal", "CreditCard") and need to process them.
*   **Use**: **Factory Pattern**. `PaymentFactory.Create(type)` returns `IPaymentProcessor`.

**42. Observer**: When a Stock Price changes, updates need to be sent to the UI, the Database, and an Email alert.
*   **Use**: **Observer Pattern** (or C# Events). `StockTicker` publishes, others subscribe.

**43. Decorator**: You have a `Coffee` class. You want to add `Milk`, `Sugar`, `Caramel` at runtime, calculating cost dynamically.
*   **Use**: **Decorator Pattern**. Wrap the object: `new Milk(new Sugar(new Coffee()))`.

**44. Strategy**: The "15 User Types" discount problem (from our practice).
*   **Use**: **Strategy Pattern**. Swap algorithms at runtime.

**45. Adapter**: You have a 3rd party `SonyLogSystem` that uses `Log(msg)`. Your app expects `ILogger.Write(msg)`.
*   **Use**: **Adapter Pattern**. Create a wrapper that implements `ILogger` and calls `SonyLogSystem` inside.

**46. Repository**: You want to decouple your business logic from Entity Framework or SQL queries.
*   **Use**: **Repository Pattern**. `GetById(int id)`, `Save(T entity)`.

**47. Unit of Work**: You are saving an `Order` and reducing `Inventory`. Both must succeed or both must fail.
*   **Use**: **Unit of Work**. Manages the transaction scope. `_unitOfWork.Commit()`.

**48. Command (CQRS)**: You want to separate Read operations from Write operations for performance.
*   **Use**: **CQRS**. `GetOrderQuery` vs `CreateOrderCommand`.

**49. Proxy**: You want to load a heavy Image only when it's actually requested to be drawn on screen.
*   **Use**: **Virtual Proxy** (Lazy Loading).

**50. Builder**: You have a complex object `Car` with 20 optional parameters (Sunroof, GPS, Color, RimSize...).
*   **Use**: **Builder Pattern**. `new CarBuilder().WithGPS().WithRedColor().Build()`.

**(51-70: Scenarios)**
*   **51. Null Object Pattern**: Returning `null` forces everyone to check `if (x != null)`. Fix: Return `NullCustomer` (does nothing, throws no errors).
*   **52. Facade**: A customized complex subsystem (Auth + Logging + DB + Cache). You want a simple `StartApp()` method. Facade wraps the complexity.
*   **53. Template Method**: Abstract class defines the skeleton of an algorithm.
*   **54. Composite**: Files and Folders. A Folder contains Files or other Folders. Treat them uniformly.
*   **55. Iterator**: Foreach loop logic. `IEnumerable` in C#.
*   **56. State Pattern**: Order status: New -> Paid -> Shipped. Behavior changes based on state (can't ship a New order).
*   **57. Chain of Responsibility**: Request processing pipeline. Middleware in ASP.NET Core is a classic example.
*   **58. Mediator**: UI components (Buttons, ListBoxes) talking to each other directly creates a mess. Use a Mediator to handle communication.
*   **59. Memento**: Implementing "Undo" / "Ctrl+Z" functionality. Save state snapshots.
*   **60. Prototype**: Creating a new object is expensive (DB calls). You want to clone an existing one. `ICloneable`.
*   **61. Dependency Injection**: The core architectural pattern for loose coupling.
*   **62. MVC**: Model-View-Controller. Separation of UI concerns.
*   **63. MVVM**: Model-View-ViewModel. WPF/bound UIs.
*   **64. Microservices**: Breaking a monolith into small services communication over HTTP/gRPC.
*   **65. Gateway**: API Gateway. Aggregates responses from multiple microservices for the frontend.
*   **66. Circuit Breaker**: Prevent cascading failures when a service is down. (Polly).
*   **67. Retry Pattern**: Transient failure in network? Retry 3 times.
*   **68. Outbox Pattern**: Saving to DB and publishing an Event. Ensure consistency via an "Outbox" table.
*   **69. Event Sourcing**: Storing *state changes* (events) instead of current state.
*   **70. Lazy Loading**: Loading data only when accessed. (EF Core Virtual properties).

---

## 💻 Section 4: C# & .NET Specific Scenarios (Questions 71-100)

**71. Async/Await**: You call `.Result` on a Task in a standard API Controller.
*   **Consequence**: **Deadlock** (in older ASP.NET) or simply creating ThreadPool starvation. Always use `await`.

**72. String vs StringBuilder**: You are concatenating a string inside a loop of 10,000 items.
*   **Answer**: Strings are immutable. This creates 10,000 string objects. Use `StringBuilder`.

**73. IDisposable**: A class wraps a database connection.
*   **Requirement**: Must implement `IDisposable` to release the unmanaged resource deterministically.

**74. Using Statement**: What happens under the hood?
*   **Answer**: It’s a `try/finally` block that calls `.Dispose()` in the finally ensures cleanup even on error.

**75. Extension Methods**: You want to add a method `WriteJson()` to the sealed `string` class.
*   **Answer**: Create a static class with `this string` parameter.

**76. Ref vs Out**: You need to return 2 values from a method.
*   **Answer**: `out` implies the method *must* assign it. `ref` implies it was initialized before passing.

**77. Struct vs Class**: You are designing a `Point(x,y)` object for a high-performance graphics engine (millions of points).
*   **Answer**: Use `struct` (Value Type). Allocated on Stack (or inline in arrays), no GC overhead.

**78. Boxing/Unboxing**: `object obj = 10;` (int to object).
*   **Optimization**: Avoid this in hot paths. It allocates memory on the heap.

**79. Yield Return**: You are returning a list of 1,000,000 items from a DB reader.
*   **Answer**: Use `yield return`. It creates a state machine and streams items one by one rather than loading all into memory first.

**80. IEnumerable vs IQueryable**:
*   `IEnumerable`: In-memory filtering.
*   `IQueryable`: Translates to SQL (runs on database). Crucial distinction in EF Core.

**(81-100: Rapid Fire)**
*   **81. Reflection**: Reading metadata at runtime. Powerful but slow.
*   **82. Attributes**: Metadata tags (`[Obsolete]`, `[Key]`).
*   **83. Generics**: `List<T>`. Type safety and performance (no boxing).
*   **84. Nullable Types**: `int?`.
*   **85. Coalescing Operator**: `??`. `x ?? y` (if x is null, use y).
*   **86. LINQ**: Language Integrated Query.
*   **87. Deferred Execution**: LINQ query doesn't run until you Iterate (ToList, foreach).
*   **88. AsNoTracking()**: Optimization for Read-Only queries in EF Core (skips change tracker).
*   **89. Middleware**: The HTTP pipeline steps in ASP.NET Core.
*   **90. Dependency Life cycles**: Transient (new every time), Scoped (per HTTP request), Singleton (forever).
*   **91. Kestrel**: The cross-platform web server for ASP.NET Core.
*   **92. Global Exception Handling**: Middleware to catch all errors and return standard JSON.
*   **93. Value Objects**: DDD concept. Objects defined by their value (e.g. `Money`, `Email`), not ID. Immutable.
*   **94. Entity**: Defined by Identity (ID).
*   **95. Aggregate Root**: The main entity that controls access to a cluster of objects (Order controls OrderItems).
*   **96. Anti-Corruption Layer**: Layer to translate between dirty legacy systems and clean domain.
*   **97. Indexers**: Accessing a class like an array `myOb[0]`.
*   **98. Dictionary vs List**: Lookup time. Dictionary is O(1) (Hash map). List is O(n).
*   **99. HashSet**: Unique list, fast lookup.
*   **100. Records**: C# 9 feature. Immutable reference types with value semantics. Great for DTOs.
