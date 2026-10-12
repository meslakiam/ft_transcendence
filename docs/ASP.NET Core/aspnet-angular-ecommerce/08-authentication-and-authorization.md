# 08 - Authentication and Authorization

In an e-commerce app, there are two important ideas:

- authentication: who the user is
- authorization: what the user is allowed to do

## Authentication

Authentication answers the question:

"Who is this user?"

A user signs in with email and password or another login method.

Once authenticated, the app knows the user identity.

## Authorization

Authorization answers the question:

"What can this user do?"

Examples:

- a customer can view products and place orders
- only an admin can manage inventory
- a guest user can browse but not buy

## Why it matters in e-commerce

Example:

- A customer can add items to cart and checkout
- An admin can add a new product or update stock
- A guest may only browse products

## Tokens

In modern web apps, after login the server often returns a token.

This token is sent with later requests to prove identity.

For example, one request may look like:

```http
GET /api/orders
Authorization: Bearer <token>
```

## JWT

JWT stands for JSON Web Token.

It is a common way to represent authentication information in web apps.

The token usually contains claims like:

- user ID
- email
- role

## Example flow

1. User enters email and password
2. Angular sends login request to ASP.NET API
3. API validates user credentials
4. API returns JWT token
5. Angular stores the token
6. Angular includes token in protected requests

## Summary

Authentication tells the system who the user is.

Authorization decides what the user is allowed to do.

This is essential for e-commerce apps with customers and admins.

## Next concept

Next, we explain how Angular makes requests to the backend using HTTP services.
