# 05 - E-Commerce Architecture

An e-commerce app is usually divided into several layers.

This separation is important because it keeps the system organized and easier to maintain.

## The main layers

### 1. Frontend layer

This is the Angular application.

It shows:

- product catalog
- cart page
- checkout form
- order summary
- login page

### 2. Backend API layer

This is the ASP.NET Core application.

It handles:

- product queries
- cart updates
- order creation
- user login
- payment or order completion

### 3. Data layer

This is the database.

It stores:

- products
- users
- orders
- cart information

## Example architecture for an online store

A simple e-commerce system might look like this:

- Angular frontend
  - Product list page
  - Cart page
  - Checkout page

- ASP.NET Core API
  - GET /api/products
  - GET /api/products/{id}
  - POST /api/cart
  - POST /api/orders
  - POST /api/auth/login

- Database
  - Products table
  - Users table
  - Orders table
  - OrderItems table

## Real product flow

When a customer opens the store:

1. Angular loads the homepage
2. Angular asks the API for product data
3. ASP.NET Core reads the products from the database
4. Angular displays the products on the page

## Why architecture matters

Without structure, an app becomes messy.

The app is easier to maintain when each part has one responsibility.

- Angular focuses on user interaction
- ASP.NET focuses on business logic and API rules
- Database stores and organizes data

## Simple analogy

Think of a physical shop:

- Angular is the store display and checkout screen
- ASP.NET is the warehouse and sales system
- Database is the stockroom

## Summary

A real e-commerce app is not just frontend or backend. It is a system with clear responsibilities:

- user interface
- business logic
- persistent data storage

## Next concept

Next, we explain how data is modeled and stored in the database.
