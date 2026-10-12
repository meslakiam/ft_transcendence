# 10 - Full Request Flow

Now we will connect everything into one complete picture.

This is the most important concept in an ASP.NET + Angular application.

## The user buys a product

Imagine a customer adds a laptop to their cart and clicks checkout.

### Step 1: Angular shows the page

The browser loads the Angular app.

The product list page displays items from the backend.

### Step 2: Angular sends a request

The Angular service calls an endpoint such as:

```http
GET /api/products
```

### Step 3: ASP.NET Core receives the request

The ASP.NET backend listens for incoming HTTP requests.

A controller or endpoint matches the route and handles it.

### Step 4: Backend fetches data

The ASP.NET API reads the product data from the database.

It may use EF Core to query tables and return product records.

### Step 5: Server sends JSON response

The backend returns data like:

```json
[
  { "id": 1, "name": "Laptop", "price": 999.99 }
]
```

### Step 6: Angular renders the UI

Angular receives the JSON and displays the product cards on the screen.

### Step 7: User adds to cart

The user clicks "Add to Cart".

Angular sends another request such as:

```http
POST /api/cart
```

with the selected item details.

### Step 8: Backend validates the request

The API checks:

- is the product valid?
- is the quantity allowed?
- is the user logged in?
- is there enough stock?

### Step 9: Database updates

If valid, the backend saves or updates the cart or order information in the database.

### Step 10: Response returns to Angular

The server sends back a success response.

Angular updates the cart count and UI.

## Why this is important

This pattern is the foundation of modern web apps.

The frontend is responsible for user experience, and the backend is responsible for data integrity and business logic.

## A simple summary

Angular asks -> ASP.NET processes -> database stores/reads -> ASP.NET responds -> Angular updates the page.

That is the heart of the full-stack flow.

## Next concept

The last file explains how to continue learning and what to build next.
