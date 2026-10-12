# 04 - Angular Basics

Angular is a frontend framework built by Google.

It is used to build dynamic user interfaces in the browser.

## What Angular does

Angular helps create modern web apps that feel interactive.

In an e-commerce app, Angular handles:

- product listing pages
- shopping cart updates
- login and signup forms
- search and filters
- checkout steps

## Components

The main building block in Angular is a component.

A component is like a small UI section.

Examples:

- ProductListComponent
- ProductCardComponent
- CartComponent
- CheckoutComponent
- NavbarComponent

Each component has:

- an HTML template
- a TypeScript class
- optional CSS styling

## Templates

The template defines what the user sees.

For example, a product list template might loop through products and show their name and price.

## Services

Services in Angular are used to make HTTP calls and share logic.

For an e-commerce app, a product service might do:

- get all products
- get product by ID
- search products
- create a new order

## Angular and the browser

Angular runs in the browser and updates the page without reloading the entire site.

This makes apps feel smooth and fast.

## Example

When a user searches for "headphones":

1. The Angular component captures the input
2. The product service sends a request to the ASP.NET API
3. The API responds with matching products
4. Angular updates the list on the page

## Why Angular is useful here

It is ideal for a rich storefront experience.

Users expect fast updates, interactive filters, and a clean user interface — Angular is designed for that.

## Summary

Angular is the frontend layer.

It handles what the user sees and how the app reacts to clicks, searches, and form input.

## Next concept

In the next file, we will connect both sides into an e-commerce app architecture.
