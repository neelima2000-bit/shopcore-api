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
