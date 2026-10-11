# 02.20 — A Dialog with Custom Events: Trail Runners Club

> **Main topic:** showing a component conditionally, and closing it with a custom event that carries no data (`EventEmitter<void>`) — [NG_S02_5.md §1](../../../md/NG_S02_5.md#1-showing-a-component-conditionally-the-newtaskcomponent) · [§2](../../../md/NG_S02_5.md#2-the-new-task-dialog--a-cancel-event)
> **Also uses:** `@if` / `@else` (S02.4 §2), outputs (S02.3 §5), event binding (S02.2 §7)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The running club's page has a **Join the newsletter** button. It should open a dialog, and the dialog should close when you click the dark backdrop or **Not now**, and thank you when you click **Subscribe**. The dialog decides **when** to close, but the page decides **whether** it's shown, so the dialog has to tell the page with events that carry no value. On the way, you'll see why a button inside a form needs `type="button"`.

## Revise first (10 min)

- [§1 Showing a Component Conditionally](../../../md/NG_S02_5.md#1-showing-a-component-conditionally-the-newtaskcomponent): `isAddingTask`, `@if`, and type inference.
- [§2 The New Task Dialog & a `cancel` Event](../../../md/NG_S02_5.md#2-the-new-task-dialog--a-cancel-event): `EventEmitter<void>`, `emit()` with no value, and the **Warning!** about `type="button"`.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/app.ts` + `app.html`: the page, a **Join the newsletter** button (it does nothing yet), two `TODO`s, and a counter at the bottom: `Popups opened: 0`. `openCount` is already a property.
- `src/app/newsletter-dialog/`: the `NewsletterDialog` component. Its template is a prepared, plain HTML dialog: a backdrop `<div>`, a `<dialog open>`, a form with an email input, and two buttons. Its class is empty. Nothing uses it yet.
- All the CSS: finished.

The counter is your helper: it only goes back to `0` when the whole page **reloads**.

## Tasks

### Task 1 — Open the dialog

1. In `App`, add a property `isDialogOpen` that starts as `false` (no type annotation: TypeScript infers it).
2. Write `onOpenDialog()`: it sets `isDialogOpen` to `true` and adds 1 to `openCount`. Call it from the **Join the newsletter** button.
3. Replace the Task 1 `TODO` with `<app-newsletter-dialog />`, rendered **only** while `isDialogOpen` is `true`. Register the component.

Click the button: the dialog opens over a dark backdrop, and the counter shows `1`. You can't close it yet.

### Task 2 — Close it with a custom event

1. In `NewsletterDialog`, create an output `close` that emits **nothing** (`void`), and a method `onClose()` that emits it.
2. Call `onClose()` when the **backdrop** is clicked, and when **Not now** is clicked.
3. In `App`, listen to `close` and set `isDialogOpen` back to `false` in a method `onCloseDialog()`.

Open the dialog and click the dark backdrop: it closes, and the counter keeps its number.

### Task 3 — The "Not now" surprise

1. Open the dialog (the counter shows `2`, for example) and click **Not now**.
2. The dialog closes… but look at the **address bar** and the **counter**. Write in `answers.md` what you see in both, and what really happened.
3. Fix the **Not now** button in `newsletter-dialog.html`. Look at the **Subscribe** button next to it for a hint.

Now **Not now** closes the dialog, the address stays `localhost:4200/`, and the counter keeps counting.

### Task 4 — Subscribe

1. In `NewsletterDialog`, create a second output, `join`, that also emits nothing, and a method `onJoin()`. Call it from **Subscribe**.
2. In `App`, add `isSubscribed = false` and a method `onJoined()` that sets it to `true` and closes the dialog. Listen to `join`.
3. Replace the Task 4 `TODO` and the **Join the newsletter** button with an `@if` / `@else`: when subscribed, show `<p class="thanks">Thanks for subscribing! 🎉</p>`; otherwise, the button.

## Rules

- The dialog never changes `isDialogOpen` or `isSubscribed` itself: it only emits `close` and `join`.
- Both outputs are typed with `void` and emitted without a value.
- Don't change the CSS. In `newsletter-dialog.html`, only add event bindings and the one fix of Task 3.

## Expected result

| You do | Dialog | Bottom of the page | Address |
|---|---|---|---|
| (start) | closed | `Popups opened: 0` | `/` |
| Join the newsletter | open | `Popups opened: 1` | `/` |
| click the backdrop | closed | `Popups opened: 1` | `/` |
| Join, then Not now | closed | `Popups opened: 2` | `/` |
| Join, then Subscribe | closed, and `Thanks for subscribing! 🎉` replaces the button | `Popups opened: 3` | `/` |

## Done when

- [ ] Task 1: the dialog only exists in the DOM while `isDialogOpen` is `true`
- [ ] Task 2: the backdrop and **Not now** close it through the `close` event
- [ ] Task 3: what you saw is written down, and **Not now** no longer reloads the page
- [ ] Task 4: **Subscribe** swaps the button for the thank-you message
- [ ] Rules: two `void` outputs, the dialog only emits

## Bonus (optional)

Show how many popups were opened **before** the user subscribed, inside the thank-you message: `Thanks for subscribing! 🎉 (after 3 popups)`. Do you need a new property, or is `openCount` enough?

## Hints

<details><summary>Task 1</summary>

`@if (isDialogOpen) { <app-newsletter-dialog /> }`. Setting the property to `true` is all it takes: Angular adds the component to the DOM.

</details>

<details><summary>Task 2</summary>

`@Output() close = new EventEmitter<void>();` and `this.close.emit();`. In `App`: `(close)="onCloseDialog()"`. No `$event` is needed: there's no value.

</details>

<details><summary>Task 3</summary>

Read the **Warning!** at the end of [§2](../../../md/NG_S02_5.md#2-the-new-task-dialog--a-cancel-event). What does a `<button>` inside a `<form>` do by default? Where did the `?email=` in the address come from?

</details>

<details><summary>Task 4</summary>

The same pattern as `close`, a second time. `onJoined()` changes two properties.

</details>
