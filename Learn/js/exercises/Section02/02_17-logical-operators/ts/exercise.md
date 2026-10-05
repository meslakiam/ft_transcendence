# 02.17 TS — What `&&` and `||` Return: Smart home panel, typed

> **TS part of:** [02.17 — Logical Operators](../exercise.md) (the same home, rules and panel)
> **Main topic:** the types show that `&&` / `||` return one of their values, typed rules, and a `Record` that can't forget a device — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types), [TS_S07.md §9–10](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type)
> **Also uses:** object type aliases (TS_S02 §9), tuples (TS_S02 §6), indexed access on an array type (TS_S10 §8), typed `querySelector` (TS_S15 §5), short-circuiting (JS S09 §5), event bubbling (JS S13 §6), `classList.toggle` (JS S07 §8)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

The smart home again: 4 device rules made of `&&`, `||` and `!`. First the types show you something the JS part only told you: `a && b` gives back `a` or `b`, not always a boolean. Then the alarm bug (a missing `( )`): every value is a boolean, so TypeScript **can't** see it, and you catch it with a small typed test table instead. Last, the 4 devices become a list with `as const`, and a `Record` makes sure every device has a rule, which drives both the console report and the panel. You train typing rules, and knowing what types can and can't check.

## Revise first (10 min)

- [JS S09 §5 Short Circuiting](../../../../md/JS_S09.md#5-short-circuiting--and-): `&&` and `||` return one of their values.
- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types).
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type) (the note: literal keys) and [§10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const).
- [TS_S10 §8](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types): `Type[number]`, the type of the elements.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 5 states of the JS part (no types yet), and one `// TODO Task N` marker per task.
- `index.html`: the control panel of the JS part (`../style.css`): the inputs `#is-home`, `#is-night`, `#window-open`, `#door-open` (checkboxes) and `#temperature` (a slider) inside `.panel`, the `.temp-value` span, the devices `#heater`, `#ac`, `#alarm`, `#lights` (each with a `.device__state` span), and `.status`. It loads `dist/app.js`.
- `../style.css` has `.on`: a device that is on.

**The rules** (the same as the JS part):

| Device | ON when |
|---|---|
| heater | someone is home, it's under 19 °C, and the window is **not** open |
| AC | someone is home, it's over 27 °C, and the window is **not** open |
| alarm | **nobody** is home, and the window **or** the door is open |
| lights | it's night and someone is home |

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_17-logical-operators/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Typed rules

1. Create the type alias `HomeState`, and give it to the 5 states.
2. Write `const welcome = evening.isHome && 'Welcome home';` and hover over `welcome`. Write its type: is it a boolean? Then delete the line.
3. Create the function type `HomeRule`: takes a `HomeState`, returns a boolean.
4. Write the 4 rules as constants of type `HomeRule`: `heaterOn`, `acOn`, `lightsOn`, and `alarmOn` written **without** any `( )`, in the order of the English sentence (the bug of the JS part).
5. On purpose, write `lightsOn` as `s.isNight && s.isHome && s.temperature`. Write the error, then undo.

### Task 2 — A test table for the bug TypeScript can't see

1. Run `tsc`: `alarmOn` has the bug, and there's no error. Answer in a comment: why can't TypeScript find it?
2. Create `const alarmTests: [HomeState, boolean][]`: each item is a state and the alarm value it **must** give: `delivery` → `false`, `holiday` → `true`, `evening` → `false`.
3. Loop over it with `for…of` and destructuring, and log `Alarm test <name>: ✅` (or `❌`). Delivery fails.
4. Fix `alarmOn` with `( )`. Now the 3 lines are ✅:

```
Alarm test Delivery: ✅
Alarm test Holiday: ✅
Alarm test Evening: ✅
```

### Task 3 — The devices as data

1. Create `const DEVICES = ['heater', 'ac', 'alarm', 'lights'] as const;`, and the type `Device` from it (one of the 4 names).
2. Create `const rules: Record<Device, HomeRule>`: each device name → its rule. Remove one device on purpose, write the error, then put it back.
3. Create `const LABELS: Record<Device, string>`: the text for each device in the report (`'heater'`, `'AC'`, `'alarm'`, `'lights'`).
4. Write `getStatus(s: HomeState): string`, checked in this order: the alarm is on → `🚨 Intruder alert!` · the heater is on **and** it's night → `🌙 Warm night mode` · someone is home, the window is open **and** it's under 19 °C → `🪟 Close the window to heat` · else `✅ All good`.
5. Log one line per state. The device part is built from `DEVICES`, `LABELS` and `rules` (no device name typed in the loop):

```
Evening → heater: true · AC: false · alarm: false · lights: true → 🌙 Warm night mode
Holiday → heater: false · AC: false · alarm: true · lights: false → 🚨 Intruder alert!
Airing → heater: false · AC: false · alarm: false · lights: false → 🪟 Close the window to heat
Heatwave → heater: false · AC: true · alarm: false · lights: false → ✅ All good
Delivery → heater: false · AC: false · alarm: false · lights: false → ✅ All good
```

### Task 4 — The control panel

Write `updatePanel(): void`. It:

1. reads the 5 inputs into **one** `HomeState` (name `'Panel'`): `.checked` for the checkboxes, the slider's `.value` converted to a number
2. shows the temperature in `.temp-value`
3. for each device of `DEVICES`: the element with the id of the device gets `.on` and the text `ON` in its `.device__state` when its rule is true, else no `.on` and `OFF`
4. shows `getStatus(…)` in `.status`

Call it when the page loads, and on every `input` event of `.panel` (**one** listener).

| Try this on the page | You should see |
|---|---|
| Page load (home ✓, night ✓, 17 °C) | heater ON, lights ON · `🌙 Warm night mode` |
| Untick *At home*, tick *Door open* | only alarm ON · `🚨 Intruder alert!` |
| Tick *At home* again (door still open) | heater ON, lights ON · `🌙 Warm night mode` |
| Untick *Night*, tick *Window open*, slide to 15 °C | all OFF · `🪟 Close the window to heat` |
| Untick *Window open*, slide to 30 °C | AC ON · `✅ All good` |

## Rules

- No `any`.
- The 4 rules are `HomeRule` constants that return the expression directly: no `if`, no ternary.
- Use `( )` only where they change the result.
- The rules are written once: the report, `getStatus` and the panel reuse them.
- Change the look only with `classList`.

## Expected result

`tsc` prints nothing. **Console:** the 3 alarm test lines, then the 5 state lines. **Page:** the 5 rows of the Task 4 table.

## Done when

- [ ] Task 1: `HomeState`, the type of `welcome`, `HomeRule`, 4 rules, and the `lightsOn` error
- [ ] Task 2: the "why" answer, the test table, `❌` then 3 `✅`
- [ ] Task 3: `DEVICES`, `Device`, `rules`, `LABELS`, the missing-device error, `getStatus`, and the 5 lines
- [ ] Task 4: `updatePanel` with one listener, and the 5 rows
- [ ] Rules: no `any`, no `if` in the rules, rules written once

## Bonus (optional)

Add a 5th device, `fan`: on when someone is home, it's over 24 °C, and the AC is **off** (reuse `acOn`). Add `'fan'` to `DEVICES` and run `tsc` **before** anything else: which 2 objects does it point to? Fix them. For the page, add a `<div class="device" id="fan">` with the same markup as the others in `index.html`. Which line of `updatePanel` had to change? (None.)

## Hints

<details><summary>Task 1</summary>

`&&` gives back its left value when that one is falsy, else its right value ([JS S09 §5](../../../../md/JS_S09.md#5-short-circuiting--and-)). So `true && 'text'` is `'text'`, and `false && 'text'` is `false`. With the `HomeRule` type on the constant, `s` needs no annotation ([TS_S05 §3](../../../../../ts/md/TS_S05.md#variation-2-one-parameter--no-parentheses)).

</details>

<details><summary>Task 2</summary>

`!s.isHome && s.windowOpen || s.doorOpen` is read as `(!s.isHome && s.windowOpen) || s.doorOpen`: still a boolean, just the wrong one. Types check **what kind** of value, not **which** value. `for (const [state, expected] of alarmTests) { … }`.

</details>

<details><summary>Task 3</summary>

`type Device = (typeof DEVICES)[number];` ([TS_S10 §8](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types)). With literal keys, `Record` needs **all** of them ([TS_S07 §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type), the note). `DEVICES.map((d) => …).join(' · ')`: inside, `rules[d]` is a `HomeRule`, so `rules[d](s)` calls it.

</details>

<details><summary>Task 4</summary>

The device elements have the ids `heater`, `ac`, `alarm`, `lights`: the same as the device names, so `` `#${d}` `` finds each one. The `input` event of every checkbox and of the slider bubbles up to `.panel` ([JS S13 §6](../../../../md/JS_S13.md#6-event-propagation-bubbling--capturing)).

</details>
