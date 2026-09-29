# 02.17 — Logical Operators: Smart home panel

> **Main topic:** `&&`, `||`, `!` combined in real conditions, and `( )` when you mix `&&` with `||` — [JS_S02.md §17](../../../md/JS_S02.md#17-logical-operators)
> **Also uses:** arrow functions and objects (S03 §4, §11), `else if` (S02 §15), DOM events and `classList` (S07 §3, §8), event bubbling (S13 §6)
> **Time:** ~70 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A smart home decides by itself when to switch on the heater, the AC, the alarm and the lights. Each rule is one line of `&&`, `||` and `!`. You write the rules, find the alarm bug caused by a missing `( )`, build a status message from several conditions, then connect everything to a control panel where you tick boxes and see the devices react.

## Revise first (10 min)

- [S02 §17 Logical Operators](../../../md/JS_S02.md#17-logical-operators): combining 3 conditions, and `!` inside a condition.
- [S02 §16 Boolean Logic](../../../md/JS_S02.md#16-boolean-logic-theory): the truth tables.
- [S02 §8 Operator Precedence](../../../md/JS_S02.md#8-operator-precedence): `!` first, then `&&`, then `||`.

## Starting point

- `script.js`: 5 "state" objects (`evening`, `holiday`, `airing`, `heatwave`, `delivery`), and one `// TODO Task N` marker per task. Each state has `name`, `isHome`, `isNight`, `windowOpen`, `doorOpen` and `temperature` (°C).
- `index.html`: the control panel. Inputs: `#is-home`, `#is-night`, `#window-open`, `#door-open` (checkboxes) and `#temperature` (a slider), all inside `.panel`, plus a `.temp-value` span. Devices: `#heater`, `#ac`, `#alarm`, `#lights`, each with a `.device__state` span. And a `.status` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.on` lights up a device.

**The rules:**

| Device | ON when |
|---|---|
| Heater | someone is home, it's under 19 °C, and the window is **not** open |
| AC | someone is home, it's over 27 °C, and the window is **not** open |
| Alarm | **nobody** is home, and the window **or** the door is open |
| Lights | it's night and someone is home |

## Tasks

### Task 1 — The 4 rules

Write 4 functions. Each takes a state object and **returns** a boolean, with no `if`:

`heaterOn(state)`, `acOn(state)`, `alarmOn(state)`, `lightsOn(state)`

`heaterOn(evening)` → `true` · `acOn(heatwave)` → `true` · `alarmOn(holiday)` → `true` · `lightsOn(airing)` → `false`

### Task 2 — The alarm bug

1. Write `alarmOn` first **without** any `( )`, exactly in the order of the English sentence.
2. Test it with `delivery`: someone is home, and the door is open for a parcel. Log `alarmOn(delivery)`. It says `true`: the alarm rings while you're at home!
3. Write in a comment how JavaScript really groups your expression, and why.
4. Fix it with `( )`. Now `alarmOn(delivery)` → `false` and `alarmOn(holiday)` → still `true`.

### Task 3 — The status message

Write `getStatus(state)`. It returns **one** message, checked in this order:

| # | When | Message |
|---|---|---|
| 1 | the alarm is on | `🚨 Intruder alert!` |
| 2 | the heater is on **and** it's night | `🌙 Warm night mode` |
| 3 | someone is home, the window is open **and** it's under 19 °C | `🪟 Close the window to heat` |
| 4 | anything else | `✅ All good` |

Reuse your rule functions where they fit. Then log one line per state:

```
Evening → heater: true · AC: false · alarm: false · lights: true → 🌙 Warm night mode
Holiday → heater: false · AC: false · alarm: true · lights: false → 🚨 Intruder alert!
Airing → heater: false · AC: false · alarm: false · lights: false → 🪟 Close the window to heat
Heatwave → heater: false · AC: true · alarm: false · lights: false → ✅ All good
Delivery → heater: false · AC: false · alarm: false · lights: false → ✅ All good
```

### Task 4 — The control panel

Write `updatePanel()`. It:
1. reads the 5 inputs into **one** state object (a checkbox gives `.checked`: `true` / `false`; the slider gives `.value`: a string)
2. shows the temperature in `.temp-value`
3. for each device: adds the class `.on` and the text `ON` in its `.device__state` when its rule is true, else removes `.on` and writes `OFF`
4. shows `getStatus(…)` in `.status`

Call `updatePanel()` once when the page loads, and every time any input in `.panel` changes. Use **one** listener on `.panel` for the `input` event, not 5 listeners.

| Try this on the page | You should see |
|---|---|
| Page load (home ✓, night ✓, 17 °C) | Heater ON, Lights ON · `🌙 Warm night mode` |
| Untick *At home* and tick *Door open* | only Alarm ON · `🚨 Intruder alert!` |
| Tick *At home* again (door still open) | Heater ON, Lights ON · `🌙 Warm night mode` (no alarm) |
| Untick *Night*, tick *Window open*, slide to 15 °C | all OFF · `🪟 Close the window to heat` |
| Untick *Window open*, slide to 30 °C | AC ON · `✅ All good` |

## Rules

- The 4 rule functions return the expression directly: no `if`, no ternary.
- Only `&&`, `||`, `!` and comparisons. No `==`.
- Use `( )` only where they change the result.
- `getStatus` and `updatePanel` reuse the rule functions. The rules are written **once**.
- Change the look only with `classList`.

## Expected result

**Console:** the 5 lines of Task 3, plus your Task 2 test lines.

**Page:** the 5 rows of the Task 4 table.

## Done when

- [ ] Task 1: 4 rule functions that return booleans
- [ ] Task 2: the `delivery` bug is shown, explained and fixed
- [ ] Task 3: `getStatus` in the right order, and the 5 lines
- [ ] Task 4: the panel reacts to every input, with one listener
- [ ] Rules: no `if` in the rules, rules written once

## Bonus (optional)

Add an **energy saver** rule: show `💡 Energy saver: turn off the lights` in the status when the lights are on **and** the heater and the AC are both off **and** it's warmer than 24 °C. Where in the order of `getStatus` must it go, and why? Write it with `!` on a group, then rewrite it without `!( … )` (De Morgan, §16 exercise).

## Hints

<details><summary>Task 1</summary>

"the window is **not** open" → `!state.windowOpen`. Three conditions joined with "and" → `a && b && c`.

</details>

<details><summary>Task 2</summary>

`&&` runs before `||`, like `*` before `+`. So `!a && b || c` is read as `(!a && b) || c`. With `c` true, the result is always true.

</details>

<details><summary>Task 3</summary>

`if … else if … else if … else`: the first true condition wins, so the order matters. Row 1 is simply `alarmOn(state)`.

</details>

<details><summary>Task 4</summary>

`Number(document.querySelector('#temperature').value)`. The `input` event of each checkbox and of the slider **bubbles up** to `.panel`, so one listener there catches all of them ([S13 §6](../../../md/JS_S13.md#6-event-propagation-bubbling--capturing)).
A small helper `setDevice(selector, isOn)` avoids writing the same 3 lines 4 times.

</details>
