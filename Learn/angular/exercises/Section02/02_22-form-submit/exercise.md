# 02.22 — Handling a Form: Expense Tracker

> **Main topic:** submitting a form with `(ngSubmit)`, emitting the entered data as a typed object, and adding it to a list — [NG_S02_5.md §5](../../../md/NG_S02_5.md#5-handling-form-submission-with-ngsubmit) · [§6](../../../md/NG_S02_5.md#6-using-the-submitted-data)
> **Also uses:** `[(ngModel)]` and `name` (S02.5 §3), outputs (S02.3 §5), model files (S02.4 §7), `@if` (S02.4 §2), `Number()` (JS S02)
> **Time:** ~60 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The expense list already shows three expenses and their total. Above it, the `NewExpense` form doesn't do anything yet. You connect its fields, handle its submission **in your code** (no page reload), send the new expense up to `App` as one typed object, and add it at the top of the list. The form empties itself after each expense, and refuses incomplete ones with a message. You train the full path of a form: fields → properties → submit → event → new item.

## Revise first (10 min)

- [§3 Two-Way Binding with `ngModel`](../../../md/NG_S02_5.md#3-directives--two-way-binding-with-ngmodel): the **Tip** about `name`, and the **Tip** about strings.
- [§5 Handling Form Submission with `ngSubmit`](../../../md/NG_S02_5.md#5-handling-form-submission-with-ngsubmit): the browser's default, and how `FormsModule` takes over every `<form>`.
- [§6 Using the Submitted Data](../../../md/NG_S02_5.md#6-using-the-submitted-data): `NewTaskData`, the `add` output, `unshift`, the id from the current time.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/expenses/expense.model.ts`: the `Expense` interface (`id`, `title`, `amount` in €, `date` like `'2026-10-08'`) and a `TODO`.
- `src/app/expenses/expenses-data.ts`: three expenses.
- `src/app/app.ts` + `app.html`: the list (`@for`) and a `total` getter: **finished**, except a `TODO`.
- `src/app/expenses/new-expense/`: the `NewExpense` component. Its template is a plain form (three inputs and a submit button); its class is empty.

## Tasks

### Task 1 — Connect the fields

1. In `NewExpense`, add three properties: `enteredTitle`, `enteredAmount` and `enteredDate`, all starting as `''`.
2. Unlock `ngModel`, and bind each input with two-way binding. Save and open the browser's **Console**: copy the error **code** into `answers.md`.
3. Fix it: give each input a `name` (`title`, `amount`, `date`). The error is gone.

### Task 2 — Handle the submission

1. Write `onSubmit()`. For now, it only logs the three values: `console.log(this.enteredTitle, this.enteredAmount, this.enteredDate)`.
2. Listen to the form's `ngSubmit` event.

Fill the form and click **Add expense** (or press **Enter** in a field): the console shows your values, the page **doesn't** reload, and the address stays `localhost:4200/`.

### Task 3 — Send the data up

1. In `expense.model.ts`, replace the `TODO` with an exported interface `NewExpenseData`: `title` (string), `amount` (**number**), `date` (string).
2. In `NewExpense`, create an output `add` that emits a `NewExpenseData`.
3. In `onSubmit()`, emit one object with the three values. The amount input gives a **string**: turn it into a number with `Number(…)`.
4. After emitting, empty the three fields by setting the properties back to `''` (two-way binding empties the inputs for you). Remove the `console.log`.

### Task 4 — Add it to the list

In `App`, write `onAddExpense(expenseData: NewExpenseData)` and listen to `add` in `app.html`. It adds a full `Expense` at the **start** of `expenses`:

- `id`: the current time in milliseconds, as a string;
- `title`, `amount` and `date`: from `expenseData`.

Add `Coffee`, `3.5`, `2026-10-11`: it shows at the top as `Coffee · 2026-10-11 · 3.50 €`, and the total becomes `85.00 €`.

### Task 5 — No incomplete expenses

In `NewExpense`, add a property `errorText = ''`. In `onSubmit()`, **before** emitting:

- if the title is empty, or the date is empty, or the amount isn't a number greater than 0: set `errorText` to `Please fill in all three fields.`, and stop (`return`);
- otherwise, emit as before, empty the fields, and set `errorText` back to `''`.

Replace the Task 5 `TODO` in the template: show `<p class="error">…</p>` only when there's an error text.

## Rules

- The form never reloads the page: no `action`, no `(submit)`, only `(ngSubmit)`.
- `NewExpense` doesn't know the list: it only emits `add`. `App` creates the `id`.
- `NewExpenseData` is defined once, in `expense.model.ts`, and imported with `import { type … }`.

## Expected result

| You do | The list | Total | The form |
|---|---|---|---|
| (start) | Groceries `42.50 €`, Bus pass `30.00 €`, Cinema `9.00 €` | `Total: 81.50 €` | empty |
| Add expense with empty fields | unchanged | `81.50 €` | `Please fill in all three fields.` |
| `Coffee` · `3.5` · `2026-10-11`, Add | **Coffee** `2026-10-11` `3.50 €` at the top | `Total: 85.00 €` | empty again, no error |
| `Book` · `abc` · a date, Add | unchanged | `85.00 €` | the error shows, and the fields keep what you typed |

The address bar stays `localhost:4200/` the whole time.

## Done when

- [ ] Task 1: the three fields are bound, and the `name` error is written down
- [ ] Task 2: `ngSubmit` runs `onSubmit()` without reloading the page
- [ ] Task 3: `add` emits a typed `NewExpenseData` with a **number** amount, and the form empties itself
- [ ] Task 4: the new expense shows at the top, and the total follows
- [ ] Task 5: incomplete expenses show the error and aren't added
- [ ] Rules: `ngSubmit` only, the id made in `App`

## Bonus (optional)

Make the newest expense easy to spot: give `App` a property `lastAddedId`, set it in `onAddExpense`, and add the class `new` to the `<li>` of that expense with a class binding. Add a `.expenses li.new` rule in `app.css` (for example a green left border).

## Hints

<details><summary>Task 1</summary>

`FormsModule` from `@angular/forms`, in the `imports` of `NewExpense`. The console error says exactly what's missing, and gives an example.

</details>

<details><summary>Task 2</summary>

`<form (ngSubmit)="onSubmit()">`. `FormsModule` already prevents the browser's default submission ([§5](../../../md/NG_S02_5.md#formsmodule-prevents-it-for-you)).

</details>

<details><summary>Task 3</summary>

`@Output() add = new EventEmitter<NewExpenseData>();` then `this.add.emit({ title: …, amount: Number(this.enteredAmount), date: … });`.

</details>

<details><summary>Task 4</summary>

It's `onAddTask` from [§6](../../../md/NG_S02_5.md#2-handle-it-in-the-taskscomponent): `unshift`, and `new Date().getTime().toString()` for the id.

</details>

<details><summary>Task 5</summary>

`Number('abc')` is `NaN`, and `NaN > 0` is `false`. So "not a number greater than 0" is `!(amount > 0)`.

</details>
