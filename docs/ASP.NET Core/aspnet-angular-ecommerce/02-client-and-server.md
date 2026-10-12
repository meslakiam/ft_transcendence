# 02 - Client and Server

The internet is powered by a simple conversation between two sides:

- the client
- the server

## What is a client?

A client is the part that initiates a request.

In a browser-based app, the client is usually:

- Angular app running in the browser
- JavaScript code
- HTML and CSS

The client is what the user interacts with.

## What is a server?

A server is a computer or application that listens for requests and sends back responses.

In our e-commerce example, the server may be:

- ASP.NET Core API
- database server
- authentication service

## Simple example

A customer visits the homepage.

The browser sends a request like:

- "Give me the list of products"

The server receives that request, gets the data, and responds with:

- product name
- price
- image URL
- stock quantity

## Request and response

This is the core pattern of web apps.

Request:

- browser asks for data
- server listens for the request

Response:

- server sends data back
- browser displays it to the user

## Example in an e-commerce app

When a user clicks on a product:

1. Angular sends a request to the API
2. ASP.NET Core checks the product ID
3. The database returns the matching product
4. Angular displays the product details

## HTTP

The communication uses HTTP, which stands for HyperText Transfer Protocol.

HTTP has methods such as:

- GET: read data
- POST: create data
- PUT: update data
- DELETE: remove data

For example:

- GET /api/products gets all products
- POST /api/orders creates a new order

## Why this matters

The browser cannot directly read the database. It needs a server API in the middle.

This is why we use ASP.NET Core: it acts as a safe bridge between the frontend and the database.

## Summary

The client asks. The server responds.

In an e-commerce app:

- Angular is the client
- ASP.NET Core is the server
- Database stores the real data

## Next concept

Now we will look at what ASP.NET Core is and why it is useful.
