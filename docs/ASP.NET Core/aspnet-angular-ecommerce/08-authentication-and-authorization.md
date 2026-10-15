# Authentication and Authorization in ASP.NET Core

Let's look under the hood of authentication and authorization in ASP.NET Core, step by step. We'll use an e-commerce API as an example, where users can buy products, sellers can manage their own products, and administrators can manage the platform.

The key idea is:

- **Authentication** establishes who the user is.
- **Authorization** decides what the user is allowed to do.

## 1. First, understand the three things involved

### Authentication

The server verifies the user's identity. For example, it checks a login or validates a token.

### Claims and identity

The application represents information about the authenticated user, such as their user ID and role.

A **claim** is a piece of information about a user.

For example:

- User ID: `42`
- Role: `Seller`
- Email: `alice@example.com`

### Authorization

The application checks the user's identity and permissions against the rules for the requested operation.

For example, is this user allowed to delete a product?

---

## 2. Authentication: How does the server recognize you?

Suppose a user logs into your application using an email and password.

The process looks like this:

1. The user submits their email and password.
2. The server finds the user and verifies the password.
3. The server establishes an authenticated identity.
4. The server gives the client a way to authenticate future requests.

For example, the authenticated identity might contain:

- User ID: `42`
- Role: `Seller`

### Important details

- The server should store a **password hash**, not the original password. A hash is a one-way transformation used to verify a password without storing it in plain text.
- The server normally doesn't ask for the password again with every request.
- Instead, the client sends a session cookie or access token with subsequent requests.

The cookie and token approaches work differently, but both can let the server recognize the user on later requests.

---

## 3. What happens when the user sends another request?

Let's use a **JWT access token** as our example.

JWT stands for JSON Web Token. It is a common way to authenticate requests to a REST API.

After logging in, the client might receive a token containing claims such as:

```json
{
  "sub": "42",
  "role": "Seller"
}
```

This represents user ID `42` and the role `Seller`. This is an illustrative example, not a complete real token.

When the user requests `DELETE /products/15`, the client sends the token in an HTTP header:

```http
DELETE /products/15
Authorization: Bearer <access-token>
```

### What happens under the hood?

#### Step 1: The HTTP request arrives

The request contains the access token in the `Authorization` header.

#### Step 2: Authentication middleware runs

ASP.NET Core invokes the configured authentication handler, such as the JWT bearer handler.

#### Step 3: The token is validated

The server checks whether the token is valid according to its configuration. This typically includes checking:

- **Signature:** Was the token signed using a trusted signing key?
- **Expiration:** Has the token expired?
- **Issuer:** Was it issued by a trusted authority?
- **Audience:** Was it intended for this API?

The exact checks depend on the token validation configuration.

**Important:** The server must validate the token, not simply trust its contents. A JWT can be readable without being trustworthy.

#### Step 4: ASP.NET Core establishes the user's identity

After successful validation, ASP.NET Core creates an authenticated principal containing the user's claims.

This principal is available through:

```csharp
HttpContext.User
```

For example, the claims might identify the user as ID `42` with the role `Seller`.

#### Step 5: Authorization checks permissions

ASP.NET Core evaluates the authorization rules for the requested endpoint.

For example, is this user allowed to delete product `15`?

---

## 4. Authorization: How does ASP.NET Core decide?

Once authentication has established the user's identity, ASP.NET Core can evaluate authorization rules.

For example:

```csharp
[Authorize]
[HttpDelete("{id}")]
public IActionResult DeleteProduct(int id)
{
    // Delete the product
    return NoContent();
}
```

Let's break it down:

- `[HttpDelete("{id}")]` matches a `DELETE` request to a URL such as `/products/15`.
- `[Authorize]` requires the request to satisfy the configured authorization policy. By default, this requires an authenticated user.
- If authorization succeeds, execution can proceed to the action.
- If authorization fails, the action isn't executed.

### Restricting access by role

`[Authorize]` alone doesn't mean only sellers can delete products. It requires authentication by default, but doesn't automatically impose a seller-only rule.

To restrict the endpoint to administrators:

```csharp
[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public IActionResult DeleteProduct(int id)
{
    return NoContent();
}
```

Now the user must be authenticated and have the required `Admin` role.

### What about deleting someone else's product?

Suppose Alice and Bob are both sellers.

- Alice owns product `15`.
- Bob tries to delete product `15`.

Both users may be authenticated, and both may have the `Seller` role. A role check alone cannot distinguish who owns the product.

Your application must check ownership, typically by loading the product and comparing its owner ID with the authenticated user's ID, or by using resource-based authorization.

For example, conceptually:

```text
1. Identify the authenticated user.
2. Load the requested product.
3. Compare the product's owner ID with the user's ID.
4. Allow deletion only if the ownership rule is satisfied.
```

This prevents one seller from deleting another seller's product.

---

## 5. What do HTTP 401 and 403 mean?

These two status codes are essential to understand.

### HTTP 401 — Unauthorized

Authentication is missing or invalid.

Example: a user tries to access a protected endpoint without a valid token.

### HTTP 403 — Forbidden

The user is authenticated but lacks permission.

Example: a seller tries to access an administrator-only endpoint.

For a JWT-protected API, these are typical outcomes. Cookie authentication may redirect an unauthenticated browser to a login page instead, depending on its configuration.

---

## 6. Where do these pieces go in an ASP.NET Core project?

You register authentication services and configure middleware in `Program.cs`.

For example, JWT authentication can be registered using `AddAuthentication()` and `AddJwtBearer()`.

```csharp
builder.Services
    .AddAuthentication()
    .AddJwtBearer();

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
```

This illustrates the main structure, **not a complete production-ready JWT configuration**. A real application must configure token validation parameters, including the trusted issuer, audience and signing key, or the appropriate signing-key validation mechanism.

### Understanding each line

- `AddAuthentication()` configures the authentication services.
- `AddJwtBearer()` configures the JWT bearer authentication handler.
- `AddAuthorization()` registers authorization services and policies.
- `UseAuthentication()` runs authentication against incoming requests.
- `UseAuthorization()` enforces authorization policies.
- `[Authorize]` marks controller actions or controllers that require authorization.
- `MapControllers()` makes controller endpoints available for routing.

Authentication should run before authorization so the authorization system can use the authenticated identity.

---

## 7. The complete flow

When a user requests a protected endpoint, the process is:

1. The client sends an HTTP request containing a token.
2. Authentication middleware validates the token.
3. ASP.NET Core establishes the authenticated identity and its claims.
4. Authorization checks whether the identity satisfies the endpoint's policies.
5. If authorization succeeds, the controller action can execute.
6. If authorization fails, the action is not executed, and the request receives an appropriate failure response.

For operations involving a specific resource, such as deleting a product, the application may also need to verify resource ownership.

## Key takeaway

**Authentication produces a validated identity; authorization uses that identity to make a permission decision.**

Neither automatically guarantees that a user owns a particular product. That requires an ownership check, too.
