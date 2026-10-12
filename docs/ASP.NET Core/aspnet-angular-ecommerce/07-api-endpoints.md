# 07 - API Endpoints

An API endpoint is a route that the frontend can call to ask the server for something or send it data.

In an e-commerce app, the API is the connection between Angular and the database.

## Example endpoints

### Get all products

```http
GET /api/products
```

This asks the backend for the list of available products.

### Get one product

```http
GET /api/products/5
```

This asks for the product with ID 5.

### Create an order

```http
POST /api/orders
```

This sends order details to the server.

### Login

```http
POST /api/auth/login
```

This sends a username/email and password for verification.

## HTTP methods

Common methods:

- GET: read data
- POST: create new data
- PUT: update existing data
- DELETE: delete data

## Why endpoints matter

They define what the frontend can do.

Without well-designed endpoints, the app cannot reliably work with products, carts, or orders.

## Example e-commerce route design

Your API might have routes like:

- GET /api/products
- GET /api/products/search?name=shoes
- GET /api/categories
- POST /api/cart
- GET /api/orders
- POST /api/orders/checkout

## Request body

A POST request often includes a JSON body.

Example:

```json
{
  "productId": 12,
  "quantity": 2
}
```

The ASP.NET API reads this JSON and processes it.

## Response

The server returns a response, usually JSON.

Example:

```json
{
  "id": 12,
  "name": "Running Shoes",
  "price": 89.99,
  "stockQuantity": 10
}
```

## Summary

Endpoints are the backend's public actions.

Angular calls these endpoints to get data or send actions such as "create order" or "login".

## Next concept

Next, we explain user identity and how the app knows who is logged in.
