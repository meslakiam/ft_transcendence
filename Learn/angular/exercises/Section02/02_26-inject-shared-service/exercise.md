# 02.26 — One Shared Service: Corner Bookshop

> **Main topic:** why `new` gives every component its own copy, and how dependency injection (`inject()` or the constructor) shares **one** instance — [NG_S02_6.md §3](../../../md/NG_S02_6.md#3-dependency-injection) · [§4](../../../md/NG_S02_6.md#4-the-inject-function) · [§5](../../../md/NG_S02_6.md#5-practice-completing-tasks-with-the-service)
> **Also uses:** getters (S02.2 §6), `@if` / `@for` (S02.4), event binding (S02.2 §7)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

Each book card has an **Add to cart** button, and the header shows the cart's count and total. The cart's logic is already written in a `CartService`. First you use it the "obvious" way, with `new`, and watch the header ignore every click. Then you let Angular inject **one** shared instance into both components, and everything lines up. You train the reason dependency injection exists, not only its syntax.

## Revise first (10 min)

- [§3 The problem with `new`](../../../md/NG_S02_6.md#the-problem-with-new) and [Let Angular create it](../../../md/NG_S02_6.md#let-angular-create-it-dependency-injection).
- [§4 The `inject()` Function](../../../md/NG_S02_6.md#4-the-inject-function).
- [§5 Practice](../../../md/NG_S02_6.md#5-practice-completing-tasks-with-the-service): a child component that uses the service on its own, and the **v22** note about which components Angular checks after a click.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/cart/cart.service.ts`: **finished** logic, but no decorator yet. `addBook(book)` adds a book once (a second click on the same book doesn't add it again) and logs `Cart now has N book(s)`. There are also `getBooks()`, `getCount()`, `getTotal()` and `clear()`.
- `src/app/books/`: the `Book` interface, four books, `BookList` (loops over the books) and `BookCard` (one book, with an empty `onAddToCart()`).
- `src/app/app.ts` + `app.html`: the header with `CART-COUNT` and `CART-TOTAL` placeholders, the book list, and an empty "Your cart" box with two `TODO`s.

The component tree: `App` (header + cart box) → `BookList` → `BookCard` ×4. Open the **Console** too.

## Tasks

### Task 1 — The wrong way first: `new`

1. In `BookCard`, add `private cartService = new CartService();` and make `onAddToCart()` call `addBook(this.book)`.
2. In `App`, add the same line, and two getters: `cartCount` (the service's count) and `cartTotal` (the total with 2 decimals, `toFixed(2)`). Show them in place of `CART-COUNT` and `CART-TOTAL`.
3. Click **Add to cart** on *The Silent Orchard*, then on *Maps of the North*. Write in `answers.md` what the console says each time, what the header shows, and **why**.

### Task 2 — The right way: one instance for everyone

1. Make `CartService` injectable, so that Angular creates **one** instance for the whole app (replace the `TODO`).
2. In **both** components, replace `new CartService()` with the `inject()` function.
3. Click the same two books again: the console counts `1`, then `2`, and the header shows `🛒 2 · 32.50 €`.

### Task 3 — Show the cart

In the "Your cart" box of `app.html`, replace the Task 3 `TODO`:

- when the cart is empty: `<p class="empty">Your cart is empty.</p>`;
- otherwise: a `<ul>` with one `<li>` per book title, from a getter `cartBooks` in `App` that returns the service's books.

### Task 4 — Clear the cart

Replace the Task 4 `TODO`: inside the "otherwise" part of Task 3 (under the list), add `<button>Clear cart</button>`. It calls a method `onClearCart()` in `App`, which calls the service's `clear()`. The header goes back to `🛒 0 · 0.00 €`.

### Task 5 — The constructor works too

In `App` only, replace `inject()` with constructor injection (`constructor(private cartService: CartService) {}`, like in 02.25). `BookCard` keeps `inject()`. Check that the cart still works: in `answers.md`, explain why both components still share the same cart, even though they ask for it in two different ways.

## Rules

- At the end, `new CartService()` appears nowhere.
- Don't change the methods of `CartService`: only add what makes it injectable.
- `BookCard` adds books on its own, through the service: no outputs, no events up to `App`.

## Expected result

| You do | Header | Your cart | Console |
|---|---|---|---|
| (start) | `🛒 0 · 0.00 €` | `Your cart is empty.` | |
| Add *The Silent Orchard* | `🛒 1 · 14.50 €` | The Silent Orchard | `Cart now has 1 book(s)` |
| Add *Maps of the North* | `🛒 2 · 32.50 €` | The Silent Orchard, Maps of the North | `Cart now has 2 book(s)` |
| Add *Maps of the North* again | `🛒 2 · 32.50 €` | (no change) | `Cart now has 2 book(s)` |
| Clear cart | `🛒 0 · 0.00 €` | `Your cart is empty.` | |

With `new` (Task 1), the header stays `🛒 0 · 0.00 €` and the console says `Cart now has 1 book(s)` after every click on a different book.

## Done when

- [ ] Task 1: you saw the two copies, and explained them in `answers.md`
- [ ] Task 2: `CartService` is injectable, and both components use `inject()`
- [ ] Task 3: the cart box lists the books, or says it's empty
- [ ] Task 4: **Clear cart** empties everything
- [ ] Task 5: `App` uses the constructor, `BookCard` uses `inject()`, and they share one cart
- [ ] Rules: no `new CartService()` left

## Bonus (optional)

Show `In cart ✓` instead of **Add to cart** on the books that are already in the cart: a getter `isInCart` in `BookCard` that asks the service. It works when you add a book (the click happens in that card). Now click **Clear cart**: do the cards go back to **Add to cart**? Read the **v22** note in [§9 of Part 2](../../../md/NG_S02_2.md#9-behind-the-scenes-change-detection-with-zonejs) and write in `answers.md` why not.

## Hints

<details><summary>Task 1</summary>

Each `new CartService()` builds a **separate** object with its own `books` array. How many objects are there after the page loads? (One per card, plus one in `App`.)

</details>

<details><summary>Task 2</summary>

`@Injectable({ providedIn: 'root' })` above the class (import `Injectable` from `@angular/core`). In the components: `private cartService = inject(CartService);`, with `inject` imported from `@angular/core` too.

</details>

<details><summary>Task 3</summary>

`@if (cartCount === 0) { … } @else { <ul> @for (book of cartBooks; track book.id) { … } </ul> }`.

</details>

<details><summary>Task 5</summary>

The type of the constructor parameter tells Angular **what** you need. Where does Angular get the instance from, with `providedIn: 'root'`?

</details>
