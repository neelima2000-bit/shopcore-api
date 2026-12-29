# My Interview Notes — Simple Answers

## Day 1 — 18 Dec 2026

**What is an API?**
An API is like a waiter. I ask for something, the waiter goes to the kitchen, and brings back the answer. My ShopCore API is the waiter for my shop.

**What is an endpoint?**
An endpoint is one thing the waiter can do, at one address. Example: `/health` is the address where my API says "ok, I am alive."

**What is the .NET SDK?**
The SDK is my toolbox. It has everything I need to build and run .NET apps. I use .NET 10 because it is the newest long-life version.

**My computer has .NET 10 and .NET 11. Which one does my project use?**
.NET 10. A small file called `global.json` locks my project folder to the .NET 10 toolbox, and `-f net10.0` locks the project itself. Having two toolboxes side by side is normal; the lock picks the right one.

**What is Git, and what is GitHub?**
Git is my save system on my computer. GitHub is the online save-game, so my code is safe and other people can see my work.

**Why did `/swagger` show 404?**
On .NET 10 the API template has no Swagger page. The menu is at `/openapi/v1.json`. A 404 on `/swagger` is normal, not a bug.

## Day 2 — 19 Dec 2026

**What is a class? What is an object?**
A class is a drawing of a thing, like a cookie cutter. An object is a real thing made from the drawing, like one cookie. In my practice, `Product` is the class and `pen` is an object.

**What does `Where` do? What does `OrderBy` do?**
`Where` keeps only the things that match my rule, like "price under 200". `OrderBy` arranges what is left in order, like cheapest first. Together they are LINQ — a smart way to pick and sort from a list.

**What does async mean?**
Async means: do not stand and wait. Start the work, do other work, come back when it is ready. Like rice cooking while I cut vegetables. In an API, `await` lets the shop keep answering other visitors while one slow answer is getting ready.

**Why do classes go at the bottom of my practice file?**
My practice file uses top-level statements: doing lines first. C# requires type declarations (classes) after them. Class first gives error CS8803 — it only means "wrong order".

## Day 3 — 22 Dec 2026

**What is a controller?**
A controller is a waiter for one counter of my shop. My ProductsController is the waiter at the /api/products counter. Each method inside it is one job the waiter can do.

**What is an endpoint?**
An endpoint is one job at one address, like GET /api/products/1 (show product 1) or POST /api/products (add a product). The address plus the verb (GET/POST/DELETE) together name the job.

**What do 200, 201, 204, 400, and 404 mean?**
200 = "Here you go!" (OK). 201 = "Made it!" (Created, after adding). 204 = "Done, nothing to show back" (after delete). 400 = "I did not understand your order" (Bad Request). 404 = "We do not have that" (Not Found).

**Where do my products live today, and what is the catch?**
In a static list in memory — like a whiteboard. It works while the app runs, but stopping the app erases it. Tomorrow (Day 4) I replace the whiteboard with a database notebook so products stay saved.

**What is Scalar?**
Scalar is a pretty page built from my OpenAPI menu (/openapi/v1.json). It lists every endpoint and lets me click, fill a form, and send test requests in the browser. It runs only in Development, so real visitors never see it.


## Day 4 — 22 Dec 2026

**What is EF Core?**
EF Core is an ORM — a translator between my C# and the database's SQL. I write C# (classes, LINQ), EF Core turns it into SQL commands and turns rows back into objects.

**What is a DbContext?**
DbContext is the door to my database in code. My AppDbContext has a DbSet<Product>, which represents the Products table. I register it with AddDbContext and the controller receives it by dependency injection — I never create it myself.

**What is a migration?**
A migration is a versioned recipe for changing the database layout (create table, add column). `dotnet ef migrations add` writes the recipe from my model; `dotnet ef database update` applies it. Migrations go to GitHub so any computer can rebuild the same database.

**Why is a database better than a static list?**
A static list lives in memory and dies when the app stops. A database writes to disk, so data survives restarts, and many app copies can share it. SQLite is one file locally; Azure SQL is the same idea in the cloud.

**Why are my controller methods async?**
Database calls take time. Async with await lets the server serve other requests while one query is in flight, instead of freezing a thread waiting. SaveChangesAsync writes my Add/Remove changes to the database.

**What are table, row, and column?**
Table = one page (Products). Row = one record (one product). Column = one kind of information (Name, Price). My Product class maps to the table; each object maps to a row.

## Day 5 — 27 Dec 2026: DTOs, validation, pagination

- DTO (Data Transfer Object) is the form the customer fills. CreateProductRequest has only Name and Price, so customers cannot send or change the Id. ProductResponse is what the shop shows back.
- Validation rules sit on the DTO: [Required] and [StringLength] for Name, [Range] for Price. With [ApiController], bad input automatically returns 400 before my code runs.
- Pagination shows one page at a time using Skip and Take: Skip((page - 1) * pageSize).Take(pageSize). I clamp pageSize to maximum 50 so nobody asks for everything at once.
- Interview line: "I never expose my database entity directly. I use request and response DTOs, validate with data annotations, and paginate list endpoints."

## Day 6 — 29 Dec 2026: JWT login locks

- Authentication means proving who I am.
- Authorization means deciding what I am allowed to do.
- JWT is a signed token given after login.
- The client sends it as Authorization: Bearer token.
- [Authorize] protects POST and DELETE in my API.
- Without a token, the API returns 401.
- GET stays public for everyone.
- The secret signing key stays in user-secrets locally.
- In Azure, the secret key will stay in Key Vault.
- Interview line: "I secured write endpoints with JWT bearer authentication and kept read endpoints public."