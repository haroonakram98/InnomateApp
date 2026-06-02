# Project-Based Interview Questions (InnomateApp)

This guide takes the general concepts from the "100 Questions" list and applies them directly to your code. This is exactly how a good interviewer will assess you—by asking "Why?" about your specific implementation choices.

---

## 🏗️ Part 1: OOP & Encapsulation in Action

### Question 1: Anemic vs. Rich Domain Models
**Interviewer**: "I see in `Product.cs` (Line 12) you have public setters for properties like `Price` and `Stock`, but you also have methods like `Update` and `Activate`. Why do you have both? Doesn't exposing the setters break Encapsulation?"

**Your Answer**:
> "You are right to point that out. Ideally, for a **Rich Domain Model**, those setters should be `private` or `protected` so that the state can *only* be changed via the business methods like `Update()` or `Deactivate()`.
>
> In this project, they are `public` primarily to support **Entity Framework** mapping and some cross-assembly object initialization. However, I enforce the logic using the **Factory Pattern** in `Product.Create()` (Line 46), which validates invariants like 'Price cannot be negative' before returning the object.
>
> If I were to refactor this for stricter OOP, I would make the setters `private` and use EF Core's Field Mapping to handle the database hydration."

### Question 2: Static Factory Methods
**Interviewer**: "Why do you use `Product.Create(...)` (Line 46) instead of just letting me say `new Product() { ... }`?"
**Your Answer**:
> "This is about **Invariants**. A constructor (or object initializer) doesn't explicitly tell you what is *required* for the object to be valid.
>
> By using a static factory method `Create`, I can:
> 1.  **Validate inputs** immediately (e.g., throwing `BusinessRuleViolationException` if the name is empty).
> 2.  **Express Intent**: `Product.Create` reads better than `new Product`.
> 3.  Ensure that a `Product` object never exists in an invalid state in my application."

---

## ⚡ Part 2: Entity Framework & Performance

### Question 3: AsNoTracking
**Interviewer**: "In `ProductRepository.cs` (Line 27), you use `.AsNoTracking()` in the `GetProductsWithCategoryAsync` method. Why?"

**Your Answer**:
> "That is a read-only query.
> By default, EF Core tracks changes to all entities it retrieves so it can save updates later. This adds overhead (memory and CPU) to check for changes.
> Since I am just returning a list to the UI and **not modifying** these specific objects in this transaction, `AsNoTracking()` turns off that overhead, making the query significantly faster."

### Question 4: IReadOnlyList vs IQueryable
**Interviewer**: "In your Repository interface, you return `Task<IReadOnlyList<Product>>`. Why not return `IQueryable<Product>` so the controller can filter it further?"

**Your Answer**:
> "Returning `IQueryable` from a repository is a **Leaky Abstraction**.
> If I return `IQueryable`, the Controller (or Service) could add `.Where()` or `.Include()` clauses. This means the *database logic* effectively bleeds out of the Repository and into the upper layers.
>
> By returning `IReadOnlyList` (or `IEnumerable`), I ensure the Repository is the **final boundary** for database operations. The data is materialized (fetched) right there, and the upper layers just work with the data in memory."

### Question 5: The "Include" Usage
**Interviewer**: "In `GetProductsWithCategoryAsync`, you have `.Include(p => p.Category)`. What happens fundamentally in SQL when you do that?"

**Your Answer**:
> "That translates to a **SQL JOIN** (likely a `LEFT JOIN` or `INNER JOIN`). It fetches the Product columns AND the Category columns in a single query.
> If I didn't verify this and accessed `.Category.Name` later in a loop, it would trigger the **N+1 Problem**, executing a separate query for every single product."

---

## 🏛️ Part 3: Architecture & Design Patterns

### Question 6: The Mediator Pattern (CQRS)
**Interviewer**: "I see `CreateCategoryCommand` (Line 15) and a separate `Handler`. Why complicate things? Why not just put this logic in `CategoryService`?"

**Your Answer**:
> "This is the **CQRS (Command Query Responsibility Segregation)** pattern using **MediatR**.
> 1.  **Seperation of Concerns**: The 'Command' is just a data transfer object (Input). The 'Handler' contains the logic.
> 2.  **Decoupling**: The API Controller doesn't need to know *how* a category is created or what dependencies it needs. It just sends a message.
> 3.  **Pipeline Behaviors**: Notice in `Program.cs` (Line 164) I registered `ValidationBehavior`. With MediatR, I can wrap *all* my commands with logging, validation, and error handling automatically without repeating code in every service method."

### Question 7: FluentValidation
**Interviewer**: "You are using `CreateCategoryCommandValidator` (Line 20). Why not just use Data Annotations like `[Required]` on the properties?"

**Your Answer**:
> "Data Annotations mix UI/Validation logic with the Data definition.
> **FluentValidation** allows me to separate validation rules from the specific class. It's also much more powerful—I can easily do complex rules like 'Field A is required only if Field B is X', or check database uniqueness, which is very hard to do cleanly with standard attributes."

---

## 🚀 Part 4: Dependency Injection & Middleware

### Question 8: Service Lifetimes
**Interviewer**: "In `Program.cs` (Line 60), you register `IProductService` as `AddScoped`. Why not `AddSingleton`? It seems stateless."

**Your Answer**:
> "It *looks* stateless, but it depends on `IProductRepository`, which depends on `AppDbContext`.
> `AppDbContext` **must be Scoped** because EF Core contexts are not thread-safe. If I made the Service a Singleton, it would hold onto the Context forever (Captive Dependency), causing massive bugs where different user requests would mix up transaction states.
> Therefore, the Service must also be Scoped to match the lifetime of the Context."

### Question 9: Middleware Order
**Interviewer**: "In `Program.cs` (Lines 196-202), you have `GlobalExceptionMiddleware` at the top, then `Authentication`, then `Authorization`. What happens if I swap Exception Middleware to the bottom?"

**Your Answer**:
> "Middleware works as a pipeline (Last-In, First-Out for the return trip).
> Use encapsulation/wrapping: The first middleware starts, calls `next()`, waits for the rest to finish, and *then* can catch errors.
> If `GlobalExceptionMiddleware` were at the bottom (after the Controller execution), it wouldn't be able to 'catch' exceptions thrown by the Controller because the call stack would have already unwound past it. It needs to be at the **top** to wrap everything below it."

---

## 🧪 Part 5: Testing (Scenario)

### Question 10: Mocking & UnitOfWork
**Interviewer**: "In `CreateCategoryCommandHandler`, you inject `IUnitOfWork`. How would you write a Unit Test for this handler to ensure it saves to the DB, without actually using a real DB?"

**Your Answer**:
> "I would use a mocking library like **Moq**.
> 1.  I would create a mock of `IUnitOfWork` (`var mockUow = new Mock<IUnitOfWork>();`).
> 2.  I would setup the `Categories.AddAsync` method to just return a Task.
> 3.  I would inject that `mockUow.Object` into the Handler.
> 4.  After running `Handle()`, I would `Verify` that `mockUow.SaveChangesAsync()` was called exactly once.
>
> This tests the *flow* logic (Input -> Add -> Save) without touching a slow external resource."
