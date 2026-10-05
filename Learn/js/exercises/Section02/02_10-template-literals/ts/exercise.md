# 02.10 TS — Template Literal Types: Concert e-ticket, typed

> **TS part of:** [02.10 — Strings & Template Literals](../exercise.md) (the same concert)
> **Main topic:** template literal **types**: backticks and `${}` in a type, to allow only strings of a certain shape — [TS_S10.md §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types)
> **Also uses:** literal & union types (TS_S02 §8), object type aliases (TS_S02 §9), return types (TS_S02 §10), `keyof` (TS_S10 §5), object spread (TS_S05 §5), multi-line template literals (JS S02 §10), `repeat` / `toUpperCase` (JS S09 §21–22)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

In the JS part, template literals built the **values**: the sentence, the price line, the multi-line ticket. TypeScript has the same syntax for **types**: a seat code must look like `A1`, an amount must end with ` DH`, and the event names come from the ticket's own keys. You build the e-ticket with these types, so a seat `D1` or an amount `37.5DH` is a compile error. You train template literal types next to the template literals you already know.

## Revise first (10 min)

- [TS_S10 §11 Template Literal Types](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types): all combinations of unions, event names from keys.
- [TS_S10 §5 `keyof`](../../../../../ts/md/TS_S10.md#5-extracting-keys-with-keyof).
- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types).
- [JS S02 §10](../../../../md/JS_S02.md#10-strings--template-literals): multi-line template literals.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the constant `SERVICE_FEE_RATE` (5%), and one `// TODO Task N` marker per task.
- `index.html`: the ticket page of the JS part (`../style.css`): an empty `<p class="buyer">` and an empty `<pre class="ticket">`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_10-template-literals/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Seat codes

The concert hall has 3 zones (`A`, `B`, `C`) with 4 seats each (`1` to `4`).

1. Create `Zone` (a union of 3 string literal types) and `SeatNumber` (a union of 4 **number** literal types).
2. Create `SeatCode` with a template literal type made of `Zone` and `SeatNumber`. Hover over `SeatCode`: how many codes does it allow? Write them.
3. Create `const seats: SeatCode[] = ['A1', 'A2', 'B4'];` and log:

```
Seats: A1, A2, B4
```

4. Add `'D1'`, then `'a1'`, to the array on purpose (one at a time). Write both errors, then remove them.

### Task 2 — Amounts

1. Create `Amount`: any number followed by ` DH` (a template literal type with `number` inside).
2. Write `dh(value: number): Amount`. `dh(250)` → `'250 DH'`.
3. Create `const ticketPrice = 250;` and log this line. The total is the number of seats × the price, the fee is the total × `SERVICE_FEE_RATE`, every amount through `dh`:

```
Total: 750 DH + 37.5 DH fee = 787.5 DH
```

4. Write `const fee: Amount = '37.5DH';` (no space) on purpose. Write the error, then delete the line.

### Task 3 — The ticket

1. Create the type alias `Ticket`:

| Property | Type | Value for this ticket |
|---|---|---|
| `artist` | string | `'The Atlas Echoes'` |
| `venue` | string | `'Anfa Park'` |
| `city` | string | `'Casablanca'` |
| `day` | number | `14` |
| `month` | string | `'June'` |
| `year` | number | `2027` |
| `ticketPrice` | number | `ticketPrice` |
| `seats` | an array of `SeatCode` | `seats` |
| `holder` | string | `'Yassine'` |

2. Create `const ticket: Ticket`.
3. Write `ticketText(t: Ticket): string`. It returns **one** multi-line template literal (the dashed lines are 30 `-`, made with `repeat`; no line starts with a space). Log `ticketText(ticket)`:

```
------------------------------
THE ATLAS ECHOES — LIVE
Anfa Park, Casablanca
14 June 2027
Seats: A1, A2, B4
3 × 250 DH = 750 DH
Holder: Yassine
------------------------------
```

### Task 4 — Event names from the keys

1. Create `TicketEvent`: the keys of `Ticket`, each followed by `Changed` (`keyof` inside a template literal type). Hover over it and write 3 of the names.
2. Write `notify(event: TicketEvent): void`, which logs `🔔 <event>`.
3. Call `notify('seatChanged')` (no `s`) on purpose. Write the error, then delete the call.
4. Write `changeSeats(t: Ticket, newSeats: SeatCode[]): Ticket`. It calls `notify('seatsChanged')` and returns a **new** ticket with the new seats (it doesn't change `t`).
5. Create `const updated = changeSeats(ticket, ['A1', 'A2', 'C3']);` and log its seats:

```
🔔 seatsChanged
Seats: A1, A2, C3
```

### Task 5 — The page

- `.buyer` (`<p>`): `Yassine bought 3 tickets for The Atlas Echoes.`
- `.ticket` (`<pre>`): `ticketText(updated)`

Every value comes from `updated`.

## Rules

- No `any`, no `as`.
- Template literals for every text with a value. No `+` to join strings.
- Never type a result (`750`, `37.5`, `787.5`, `3`) or the upper-case name. Compute them.
- `changeSeats` doesn't change its parameter.

## Expected result

`tsc` prints nothing. **Console:**

```
Seats: A1, A2, B4
Total: 750 DH + 37.5 DH fee = 787.5 DH
------------------------------
THE ATLAS ECHOES — LIVE
Anfa Park, Casablanca
14 June 2027
Seats: A1, A2, B4
3 × 250 DH = 750 DH
Holder: Yassine
------------------------------
🔔 seatsChanged
Seats: A1, A2, C3
```

**Page:** the buyer sentence, then the ticket with the seats `A1, A2, C3`, on 8 lines.

## Done when

- [ ] Task 1: `Zone`, `SeatNumber`, `SeatCode` (the codes written down), the seats line, and the 2 errors
- [ ] Task 2: `Amount`, `dh`, the total line, and the `'37.5DH'` error
- [ ] Task 3: `Ticket`, `ticket`, and the 8 ticket lines from one template literal
- [ ] Task 4: `TicketEvent`, the `notify` error, `changeSeats`, and the 2 lines
- [ ] Task 5: the page shows the updated ticket
- [ ] Rules: no `any` / `as`, no `+` between strings, no typed results

## Bonus (optional)

A ticket needs at least 1 seat, and no seat twice. `SeatCode[]` accepts `[]` and `['A1', 'A1']`: the type checks each code, not the rules **between** the codes. Write `checkSeats(seats: SeatCode[]): string | null`. It returns an error message (`'No seat'`, `'Seat A1 twice'`), or `null` when the seats are fine. Call `changeSeats` only when it returns `null`.

## Hints

<details><summary>Task 1</summary>

`` type SeatCode = `${Zone}${SeatNumber}`; ``: TypeScript builds **all the combinations** ([TS_S10 §11](../../../../../ts/md/TS_S10.md#all-combinations-of-string-literal-types)). Numbers in a template literal type become text: `1` becomes `'1'`.

</details>

<details><summary>Task 2</summary>

`` type Amount = `${number} DH`; `` allows `'250 DH'` and `'37.5 DH'`, but not `'250DH'`. Inside `dh`, `` return `${value} DH`; `` fits the return type.

</details>

<details><summary>Task 3</summary>

Start the lines at the very left of the file, even inside the function: every space inside the backticks is part of the string ([JS S02 §10](../../../../md/JS_S02.md#10-strings--template-literals)). `'-'.repeat(30)` ([JS S09 §22](../../../../md/JS_S09.md#22-strings--part-3)).

</details>

<details><summary>Task 4</summary>

`` type TicketEvent = `${keyof Ticket}Changed`; `` ([TS_S10 §11](../../../../../ts/md/TS_S10.md#event-names-from-property-names)). The new ticket: `{ ...t, seats: newSeats }`.

</details>
