These are the REST API endpoints included in Role A — Tech Lead · Backend Core · Database, based strictly on your assigned responsibilities.

The exact URLs are proposed conventions, since your task list doesn't specify endpoint names.

## 1. Products and Listings APIs

| Method | Endpoint                   | Description                                                   |
| ------ | -------------------------- | ------------------------------------------------------------- |
| GET    | `/api/products`            | List products with pagination, sorting, filtering, and search |
| GET    | `/api/products/{id}`       | Get product details                                           |
| POST   | `/api/products`            | Create a product (seller)                                     |
| PUT    | `/api/products/{id}`       | Update a product (owner only)                                 |
| DELETE | `/api/products/{id}`       | Delete a product (owner only)                                 |
| GET    | `/api/sellers/me/products` | Get the authenticated seller's products                       |

## 2. Orders APIs

| Method | Endpoint                  | Description                             |
| ------ | ------------------------- | --------------------------------------- |
| GET    | `/api/orders`             | Get the authenticated customer's orders |
| GET    | `/api/orders/{id}`        | Get order details                       |
| POST   | `/api/orders`             | Create an order                         |
| POST   | `/api/orders/{id}/cancel` | Cancel an order                         |

Your assignment explicitly mentions the Order aggregate and Unit of Work, but does not explicitly require order CRUD endpoints. These are suggested endpoints if you are responsible for exposing order functionality.

## 3. Public API (Major Module)

These endpoints use API key authentication and rate limiting according to your access rules.

| Method | Endpoint                               | Description                |
| ------ | -------------------------------------- | -------------------------- |
| GET    | `/api/public/products`                 | List public products       |
| GET    | `/api/public/products/{id}`            | Get public product details |
| GET    | `/api/public/products/search`          | Search products            |
| GET    | `/api/public/categories`               | List product categories    |
| GET    | `/api/public/categories/{id}/products` | Get products by category   |

Requirement: At least 5 public API endpoints, API key authentication, rate limiting, and Swagger/OpenAPI documentation.

## 4. Data Export / Import APIs (Minor Module)

| Method | Endpoint                       | Description         |
| ------ | ------------------------------ | ------------------- |
| GET    | `/api/data/export?format=json` | Export data as JSON |
| GET    | `/api/data/export?format=csv`  | Export data as CSV  |
| GET    | `/api/data/export?format=xml`  | Export data as XML  |
| POST   | `/api/data/import?format=json` | Import JSON data    |
| POST   | `/api/data/import?format=csv`  | Import CSV data     |
| POST   | `/api/data/import?format=xml`  | Import XML data     |

These six examples can be implemented using just two endpoints, with the `format` query parameter selecting JSON, CSV, or XML. You still need to define which entities can be imported or exported.

## 5. Notification APIs (Shared with C)

Your responsibilities explicitly cover producing notification events through an EF Core `SaveChanges` interceptor.

| Event           | Trigger              |
| --------------- | -------------------- |
| `EntityCreated` | An entity is created |
| `EntityUpdated` | An entity is updated |
| `EntityDeleted` | An entity is deleted |

No notification REST endpoint is explicitly assigned to A. The interceptor raises events internally, while the notification delivery functionality is coordinated with C.

## Summary

| API group             | Scope                                  | Endpoint count        |
| --------------------- | -------------------------------------- | --------------------- |
| Products and listings | Explicit CRUD responsibility           | 6 proposed            |
| Orders                | Aggregate assigned; endpoints optional | 4 proposed            |
| Public API            | Explicit requirement                   | 5                     |
| Export / Import       | Explicit module                        | 2                     |
| Notifications         | Internal events, shared with C         | 0 explicitly required |

Important: EF Core, repositories, specifications, Redis, migrations, Unit of Work, rate limiting, API key handlers, and `SaveChanges` interceptors are mostly internal backend components, not separate REST endpoints. Swagger documents your APIs at endpoints such as `/openapi/v1.json` or `/swagger`, depending on configuration.

For Role A, your clearest API deliverables are Product CRUD, at least five public API endpoints, and JSON/CSV/XML import-export functionality. Order endpoints and notification endpoints depend on the agreed API contract with the other developers.