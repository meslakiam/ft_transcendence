# 03 - ASP.NET Core Basics

ASP.NET Core is a framework for building web applications and APIs with C#.

It is used to create the backend of websites and services.

## Why ASP.NET Core?

ASP.NET Core is popular because it is:

- fast
- secure
- cross-platform
- well-suited for APIs and web apps
- easy to connect to databases

## What does ASP.NET Core do?

It receives HTTP requests from Angular or other clients and handles them.

For example, it may:

- return products from a catalog
- save a new customer order
- validate a login request
- check stock before checkout

## The server program

A typical ASP.NET Core project starts with a Program.cs file.

That file configures:

- the web app
- services
- middleware
- routing
- database connection

## Middleware

Middleware is a series of steps that process each request.

Examples:

- logging requests
- checking authentication
- validating user input
- handling errors

In a simple API, the request might pass through:

1. receive request
2. inspect route
3. validate data
4. run business logic
5. return a response

## Controllers and endpoints

ASP.NET Core often uses controllers or minimal APIs to define routes.

For e-commerce, we may have endpoints like:

- GET /api/products
- GET /api/products/5
- POST /api/orders
- POST /api/auth/login

These endpoints are the backend actions that Angular calls.

## A practical example

Suppose a customer wants to buy a laptop.

The front-end sends:

- GET /api/products/42

The backend:

- looks up product 42
- reads the database
- sends the laptop details back

## ASP.NET Core in an e-commerce project

A typical backend will handle:

- Product catalog
- Cart operations
- Checkout
- Orders
- Users and authentication
- Admin management

## Summary

ASP.NET Core is the backend engine of the application.

It listens to browser requests, runs business logic, connects to the database, and sends back the right data.

## Next concept

The next file explains the frontend side: Angular.
