# 01 - Web Applications From Zero

A web application is a program that runs on a server and is accessed through a browser.

You do not install the app on the user's computer. Instead, the user opens a website in Chrome, Edge, or Firefox, and the app responds over the internet.

## Real-world example: e-commerce app

Imagine an online store called "ShopWave".

A customer can:

- visit the homepage
- browse products
- search for a product
- add items to cart
- login
- place an order

That is not one single program in one place. It is usually built from multiple parts.

## The basic idea

A web application often has:

- frontend: what the user sees and clicks
- backend: the logic and business rules
- database: where the data is stored

## Frontend

The frontend is the part users interact with.

For e-commerce, this includes:

- product cards
- shopping cart panel
- checkout form
- login page
- order history page

In Angular, this is built with components, templates, and services.

## Backend

The backend runs on a server and handles requests like:

- get all products
- add item to cart
- save order
- validate login
- check product stock

In ASP.NET Core, the backend is often implemented as an API.

## Database

The database stores information like:

- product names and prices
- user accounts
- shopping cart contents
- order records

A common database for .NET apps is SQL Server, PostgreSQL, or SQLite.

## A simple flow

When a customer visits the product page:

1. The browser loads the Angular app
2. Angular asks the backend for products
3. ASP.NET Core reads from the database
4. The backend returns product data to Angular
5. Angular shows the products on the page

## Why this is important

Modern apps are split into separate parts because it is easier to manage.

- Frontend developers focus on design and user experience
- Backend developers focus on logic, security, and data
- Database administrators focus on storing and protecting information

## Summary

A web application is a system where:

- the browser sends requests
- the server responds
- data is stored in a database

For an e-commerce website, this means the storefront, order logic, and stock data are all connected.

## Next concept

In the next file, we will learn how the client and server communicate.
