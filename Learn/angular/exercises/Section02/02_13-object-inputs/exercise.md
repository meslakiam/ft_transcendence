# 02.13 — Object Inputs & Possibly Undefined Values: My Contacts

> **Main topic:** passing whole objects as inputs, typed with an interface, and handling values that may be `undefined` — [NG_S02_3.md §9](../../../md/NG_S02_3.md#9-typescript-possibly-undefined-values--union-types) · [§10](../../../md/NG_S02_3.md#10-accepting-objects-as-inputs-object-types) · [§11](../../../md/NG_S02_3.md#11-typescript-type-aliases--interfaces)
> **Also uses:** outputs and `$event` (S02.3 §5), `find` (S02.3 §8), getters (S02.2 §6), `??` (JS S09)
> **Time:** ~60 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

A small address book: a list of contacts on the left, the selected contact's details on the right. Each list item gets a **whole contact object** as its input, typed with an interface. The details panel must also work when **no** contact is selected, and when a contact has no email. You train describing data with `type` and `interface`, and writing code that never crashes on `undefined`.

## Revise first (10 min)

- [§8 Exercise: the TasksComponent](../../../md/NG_S02_3.md#8-exercise-the-taskscomponent): `find` and the selected item.
- [§9 Possibly Undefined Values & Union Types](../../../md/NG_S02_3.md#9-typescript-possibly-undefined-values--union-types): `!` only when you're sure, optional inputs with `?`, `?.` and the ternary fallback.
- [§10 Object Types](../../../md/NG_S02_3.md#10-accepting-objects-as-inputs-object-types) and [§11 Type Aliases & Interfaces](../../../md/NG_S02_3.md#11-typescript-type-aliases--interfaces).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/contacts-data.ts`: three contacts. **Lucas has no `email`**. The file has no types yet.
- `src/app/contact-item/`: `ContactItem`, one button in the list. Its class is empty; its template has `NAME` and `GROUP`.
- `src/app/contact-details/`: `ContactDetails`, the panel on the right. Its class is empty; its template has words in CAPITALS.
- `src/app/app.ts` + `app.html`: `App` has `contacts`, an empty list with a `TODO`, the details panel, and a **Clear selection** button.
- `answers.md`: blanks for the errors you'll meet.

## Tasks

### Task 1 — Describe the data

In `contacts-data.ts`, above the array:

1. Export a **type alias** `ContactGroup`: a union of the three texts `'family'`, `'work'` and `'friends'`.
2. Export an **interface** `Contact` with `id`, `name`, `phone` (strings) and `group` (a `ContactGroup`). Add `email` as a string too, **not optional** for now.
3. Give the array its type: `export const CONTACTS: Contact[] = [ … ];`. Save: Lucas has no email, so TypeScript complains. Write the error **code** in `answers.md`.
4. Make `email` **optional**. The error is gone.
5. Change Amina's group to `'famly'` (a typo), save, and write the error **code** and its last sentence in `answers.md`. Fix the typo.

### Task 2 — A list item that takes a whole contact

In `ContactItem`:

1. Add a required input `contact` of type `Contact` (import it from `../contacts-data`, like you import a class).
2. Add an output `select` that emits a **string**, and a method `onSelect()` that emits the contact's `id`. Call it when the button is clicked.
3. In the template, show the contact's `name` and `group` in place of `NAME` and `GROUP`.

### Task 3 — The list and the selected contact

In `App`:

1. Add `selectedId = 'c1'` and a method `onSelectContact(id: string)` that stores the id.
2. Add a getter `selectedContact` that returns the contact with that id, with `find`. **No `!`**: when no contact has this id, it returns `undefined`, and that's fine.
3. In `app.html`, show the three contacts: one `<li>` with `<app-contact-item>` for `contacts[0]`, `contacts[1]` and `contacts[2]`. Pass the whole object, and listen to `select`. Register `ContactItem` in `App`.
4. Make **Clear selection** set `selectedId` to `''`.

### Task 4 — A details panel that handles `undefined`

In `ContactDetails`:

1. Add an **optional** input `contact` of type `Contact` (with `?`, not `!`). In `app.html`, bind it to `selectedContact`.
2. In the template, replace the placeholders:

   | Placeholder | Shows | Use |
   |---|---|---|
   | `NAME-OR-FALLBACK` | the name, or `No contact selected` | a ternary |
   | `PHONE` | the phone, or `—` | `?.` and `??` |
   | `EMAIL` | the getter `emailText` | a getter |

3. Write the getter `emailText`: `—` when there's no contact, `No email` when the contact has no email, otherwise the email.
4. Try a mistake on purpose: in the template, write `{{ contact.name }}` somewhere. Write the error **code** and **message** in `answers.md`, then remove it.

## Rules

- No `!` anywhere except on the required `contact` input of `ContactItem`.
- `ContactItem` and `ContactDetails` use the `Contact` interface: no inline object types.
- `App` passes whole contact objects, not single values like `[name]` or `[phone]`.
- Don't change the contacts' data (only add the types).

## Expected result

The list shows `Amina Benali` (family), `Lucas Moreau` (work) and `Sara Kim` (friends).

| You do | The details panel shows |
|---|---|
| (start) | `Amina Benali` · `📞 0612 345 678` · `✉️ amina.benali@mail.com` |
| click Lucas | `Lucas Moreau` · `📞 0698 765 432` · `✉️ No email` |
| click Sara | `Sara Kim` · `📞 0655 112 233` · `✉️ sara.kim@mail.com` |
| Clear selection | `No contact selected` · `📞 —` · `✉️ —` |

The console stays free of errors in every case: no `Cannot read properties of undefined`.

## Done when

- [ ] Task 1: `ContactGroup`, `Contact` and the array's type exist, and both errors are written down
- [ ] Task 2: `ContactItem` takes a whole `Contact` and emits its id
- [ ] Task 3: the list shows three contacts, and `selectedContact` uses `find` without `!`
- [ ] Task 4: the panel works for all four rows of the table, and the `contact.name` error is written down
- [ ] Rules: no extra `!`, the interface used everywhere

## Bonus (optional)

Rewrite `ContactGroup` as part of the interface instead (`group: 'family' | 'work' | 'friends';`), then think: which version is easier to reuse in another file? Go back to the type alias. Then answer in `answers.md`: could `ContactGroup` be an **interface**? Why not? ([§11](../../../md/NG_S02_3.md#an-interface-interface))

## Hints

<details><summary>Task 1</summary>

A union of texts: `type ContactGroup = 'family' | 'work' | 'friends';`. An optional property in an interface uses the same `?` as an optional input: `email?: string;`.

</details>

<details><summary>Task 2</summary>

It's the `UserComponent` from [§11](../../../md/NG_S02_3.md#an-interface-interface): `@Input({ required: true }) user!: User;` and `this.select.emit(this.user.id)`.

</details>

<details><summary>Task 3</summary>

The getter is the one from [§9](../../../md/NG_S02_3.md#fallback-code-optional-inputs--and--), without `!`. Hover over `selectedContact` in VS Code: its type is `Contact | undefined`.

</details>

<details><summary>Task 4</summary>

`contact ? contact.name : 'No contact selected'`. For the phone: `contact?.phone` is `undefined` when there's no contact, and `?? '—'` replaces `undefined`. In the getter, check `if (!this.contact)` first: after that `if`, TypeScript knows the contact is defined.

</details>
