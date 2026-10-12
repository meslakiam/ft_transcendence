# ASP.NET + Angular for E-Commerce (Beginner Friendly)

This folder is a beginner-friendly learning path for understanding how an ASP.NET backend and an Angular frontend work together in an e-commerce application.

The examples are based on a simple online shop where:

- Customers browse products
- Add products to a cart
- Place an order
- Log in and check out
- Admins manage store data

## How to read this guide

Start from the first file and go in order. Each file explains one concept and builds on the previous one.

## Index

1. [01 - Web Applications From Zero](01-web-applications-from-zero.md)
2. [02 - Client and Server](02-client-and-server.md)
3. [03 - ASP.NET Core Basics](03-aspnet-core-basics.md)
4. [04 - Angular Basics](04-angular-basics.md)
5. [05 - E-Commerce Architecture](05-ecommerce-architecture.md)
6. [06 - Data and Databases](06-data-and-databases.md)
7. [07 - API Endpoints](07-api-endpoints.md)
8. [08 - Authentication and Authorization](08-authentication-and-authorization.md)
9. [09 - Angular Calling the API](09-angular-calling-the-api.md)
10. [10 - Full Request Flow](10-full-request-flow.md)
11. [11 - Next Steps](11-next-steps.md)

## The big idea

An e-commerce app usually has two main parts:

- Frontend: Angular, which shows pages and interacts with the user
- Backend: ASP.NET Core, which stores data and processes business logic

The frontend is like a shop window and cash desk. The backend is like the warehouse, inventory system, and payment processing.

## Simple analogy

Think of a real shop:

- Angular is the storefront and shopping cart UI
- ASP.NET API is the staff system behind the counter
- Database is the stockroom

When a customer clicks "Add to cart", the frontend sends a request to the backend, the backend checks stock, saves the cart, and returns the latest state.

## Goal of this guide

By the end, you should understand:

- what ASP.NET Core is
- what Angular is
- how they communicate
- how a product catalog, cart, and checkout work together
- how the whole app fits together in a real e-commerce project

---

This guide is intentionally beginner-friendly. It avoids heavy jargon and explains things using real-world e-commerce examples.
