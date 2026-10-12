# 06 - Data and Databases

A database is where the application stores information.

In an e-commerce system, the database keeps records such as:

- products
- customers
- orders
- shipping details
- payment status

## Why we need a database

Without a database, the app would forget everything when the page reloads.

For example, if a product is sold out, the app needs to remember that in a proper storage system.

## Common data in an e-commerce app

### Products

Example fields:

- Id
- Name
- Description
- Price
- StockQuantity
- ImageUrl

### Users

Example fields:

- Id
- Email
- PasswordHash
- Name
- Role

### Orders

Example fields:

- Id
- UserId
- OrderDate
- Total
- Status

### OrderItems

Example fields:

- Id
- OrderId
- ProductId
- Quantity
- Price

## Entity and table concept

In ASP.NET Core, we often define classes called entities or models.

Example:

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
```

This class maps to a table in the database.

## What is EF Core?

Entity Framework Core is a .NET tool that helps map C# classes to database tables.

It helps us:

- create tables
- save data
- read data
- update records
- delete records

## Why this matters for the app

When a user buys a product, the app must:

1. check the product exists
2. check stock quantity
3. save order details
4. reduce stock if necessary

All of that is powered by the database.

## Summary

The database is the memory of the application.

It ensures that products, users, and orders are stored reliably.

## Next concept

Next, we will study the API endpoints that expose this data to the frontend.
