# 02.27 — Saving a Service's Data: Quick Notes

> **Main topic:** loading and saving a service's data with `localStorage`, `JSON.stringify` and `JSON.parse` — [NG_S02_6.md §6](../../../md/NG_S02_6.md#6-saving-the-tasks-in-localstorage)
> **Also uses:** services and `inject()` (S02.6 §3–4), the service's constructor (S02.6 §6), `private` methods (S02.6 §2)
> **Time:** ~35 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The quick-notes app works: you can add notes and delete them. But reload the page, and every change is gone. You make the `NotesService` save its notes in the browser's `localStorage` after every change, and load them when it starts. You train the last piece of the section: a service that keeps its data between visits.

## Revise first (10 min)

- [§6 Saving the Tasks in localStorage](../../../md/NG_S02_6.md#6-saving-the-tasks-in-localstorage): the constructor that loads, the private `saveTasks()`, why JSON, and where to see the data in the DevTools.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/notes/notes.service.ts`: the `NotesService`, **injectable and working**, with two default notes, `getNotes()`, `addNote(text)` and `removeNote(id)`, plus three `TODO`s.
- `src/app/notes/note.model.ts`: the `Note` interface (`id`, `text`, `createdAt`).
- `src/app/app.ts` + `app.html`: the form to add a note (`ngModel` + `ngSubmit`) and the list. **Finished**.
- `src/app/notes/note-item/`: one note, with a **Delete** button that calls the service. **Finished**.

You only change `notes.service.ts`.

## Tasks

### Task 1 — See the problem

Add a note `Water the plants`, delete `Call the dentist before Friday`, then reload the page. Write in `answers.md` what you see after the reload, and why: where do the notes live while the app runs?

### Task 2 — Save after every change

1. Write a **private** method `saveNotes()` that stores the notes under the key `quick-notes`.
2. First, try to store the array as it is: `localStorage.setItem('quick-notes', this.notes);`. Save, and write the error **code** and **message** in `answers.md`.
3. Fix it: `localStorage` only stores strings, so turn the array into a JSON string first.
4. Call `saveNotes()` at the end of `addNote` and `removeNote` (replace the two `TODO`s).

Add a note, then open the DevTools → **Application** → **Local Storage** → `http://localhost:4200`. There's a `quick-notes` key: copy the beginning of its value into `answers.md`.

Reload: the notes are **still** the two defaults. Saving works, but nothing reads the saved notes yet.

### Task 3 — Load when the service starts

Replace the last `TODO` with a **constructor** that reads the `quick-notes` key. If something was saved, turn the JSON string back into an array and replace the default notes with it.

### Task 4 — Check it

1. Add `Water the plants`, delete `Call the dentist before Friday`, and reload: the page shows `Water the plants` and `Buy oat milk and bananas`.
2. Delete both notes and reload: the page shows `No notes. Enjoy the free mind! 🌤️`. Look at the stored value: write it in `answers.md`, and why the default notes don't come back.
3. In the DevTools (**Application** → **Local Storage**), delete the `quick-notes` key (right-click → **Delete**) and reload: the two default notes are back.

## Rules

- Change only `notes.service.ts`.
- `saveNotes()` is `private`: only the service calls it.
- Use the same key, `quick-notes`, to save and to load.

## Expected result

| You do | After a reload, the page shows |
|---|---|
| (nothing saved yet) | the two default notes |
| add `Water the plants`, delete the dentist note | `Water the plants`, `Buy oat milk and bananas` |
| delete every note | `No notes. Enjoy the free mind! 🌤️` |
| delete the `quick-notes` key in the DevTools | the two default notes |

Each note shows its text, its date and time (like `10/10/26, 9:15 AM`) and a **Delete** button. The console shows no errors.

## Done when

- [ ] Task 1: what you saw after the reload is written down, and why
- [ ] Task 2: `saveNotes()` stores a JSON string after every change, and the TS error is written down
- [ ] Task 3: the constructor loads the saved notes
- [ ] Task 4: all four rows of the table work
- [ ] Rules: only the service changed, `saveNotes()` is private

## Bonus (optional)

The notes keep their dates through the reload, because `createdAt` is a **string**. What would happen with a `Date` object instead? Try it in the browser's console: `JSON.parse(JSON.stringify({ when: new Date() }))`. Is `when` still a `Date` after the round trip? Write the answer in `answers.md`.

## Hints

<details><summary>Task 2</summary>

`localStorage.setItem(key, value)`: the value must be a string. `JSON.stringify(this.notes)` turns the array into one.

</details>

<details><summary>Task 3</summary>

It's the constructor from [§6](../../../md/NG_S02_6.md#6-saving-the-tasks-in-localstorage): `localStorage.getItem('quick-notes')` gives `null` when nothing was saved, so check it with an `if` before `JSON.parse`. The constructor runs once, when Angular creates the service.

</details>

<details><summary>Task 4</summary>

After you delete every note, the stored value is the JSON string of an empty array. Is that string empty? Is it truthy?

</details>
