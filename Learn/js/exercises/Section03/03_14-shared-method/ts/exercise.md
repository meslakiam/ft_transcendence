# 03.14 TS — Challenge #3 (objects + `this`), typed: Which car uses less fuel?

> **TS part of:** [03.14 — Challenge #3 (objects + `this`)](../exercise.md) (the same 4 cars and formula; do the JS part first)
> **Main topic:** a function written **outside** any object that uses `this`: the `this` "parameter" tells TypeScript which object it works on, and every call is checked — [TS_S11.md §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind) (the `this: any` part), [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types-for-methods)
> **Also uses:** optional properties (TS_S02 §14), narrowing (TS_S02 §11), `??` (TS_S02 §15), object types (TS_S02 §9), `toFixed` (JS S02 §12)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The JS part wrote the consumption formula **once**, outside the objects, and shared it between the cars. Here you tell TypeScript what `this` is in that function, so a call with no car in front of it is a compile error, not a runtime crash. The stored `consumption` is optional (it only exists after the method ran), so TypeScript makes you handle a car whose consumption wasn't computed yet: the question the JS part only asked in a comment. You train typing `this`, and handling "not computed yet" on purpose.

## Revise first (10 min)

- [TS_S11 §9 `autobind`](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind): read only the part about `this: any`, "a special syntax for telling TypeScript what `this` inside a function refers to".
- [TS_S02 §10 Function types for methods](../../../../../ts/md/TS_S02.md#function-types-for-methods).
- [TS_S02 §15 `??`](../../../../../ts/md/TS_S02.md#the-fix-).
- [JS S03 §14 Challenge #3](../../../../md/JS_S03.md#14-challenge-3--bmi-with-objects).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the data of the cars in a comment, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the magazine page of the JS part (`../style.css`). It loads `dist/app.js`.

**Formula** (the same as the JS part): consumption = liters ÷ km × 100 (in L/100 km, **smaller** = more efficient).

| Car (`model`) | `km` | `liters` |
|---|---|---|
| Clio | 640 | 32 |
| Tucson | 500 | 38 |
| Prius | 800 | 32 |
| Logan | 400 | 20 |

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_14-shared-method/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — One function, no object yet

1. Write `calcConsumption()` as a function declaration, exactly like the JS part: it uses `this.liters` and `this.km`, stores the result in `this.consumption`, and returns it. Run `tsc` and write the error (it appears once per `this`).
2. Create `type Car`: `model` (string), `km` and `liters` (numbers), an **optional** `consumption` (number), and `calcConsumption`, a method that takes nothing and returns a number.
3. Tell TypeScript what `this` is: add `this: Car` as the **first** "parameter" of `calcConsumption`. Run `tsc`: 0 errors.
4. Call it alone: `calcConsumption();`. Run `tsc` and write the error. In the JS part, when did you find this problem? Comment the call out.

### Task 2 — Share it

1. Create `clio: Car` with its data and the function as a method, with the shorthand property `calcConsumption,`.
2. Create `tucson: Car` with **only** its data, like the JS part. Write the error. In TypeScript, a `Car` must have its method from the start: add `calcConsumption: clio.calcConsumption` in the literal of `tucson`, and the same for `prius`.
3. Call the method on the 3 cars, and log the 3 returned values on one line, then whether `clio.calcConsumption` and `tucson.calcConsumption` are the same function:

```
5 7.6 4
true
```

### Task 3 — Compare 2 cars

1. Write `compareCars(car1: Car, car2: Car): void`. Like the JS part, it reads the **stored** `consumption` (it doesn't call the method). Try `car1.consumption.toFixed(1)` first: write the error. What case does TypeScript make you handle?
2. Handle it: if one of the 2 consumptions is `undefined`, log `Compute the consumption first` and stop. Then log the line of the JS part, the more efficient car first, with 1 decimal:
   - one uses less: `Prius (4.0 L/100 km) is more efficient than Clio (5.0 L/100 km)!`
   - same value: `Clio and Logan use the same: 5.0 L/100 km.`
3. Create `logan: Car` with the shorthand property too, call its method, then:

```
Clio (5.0 L/100 km) is more efficient than Tucson (7.6 L/100 km)!
Prius (4.0 L/100 km) is more efficient than Clio (5.0 L/100 km)!
Clio and Logan use the same: 5.0 L/100 km.
```

### Task 4 — A second shared method

1. Write `tripFuel(this: Car, km: number): number`: the liters needed for `km` kilometers, computed as consumption × km ÷ 100. Write it with `this.consumption` first: write the error.
2. A car whose consumption wasn't computed yet should compute it now: use `??` with `this.calcConsumption()`.
3. Add `tripFuel` to `Car`, then to the 4 cars (the shorthand in `clio` and `logan`, `clio.tripFuel` in the others). Log:

```
Clio: 15 L for 300 km
Tucson: 22.8 L for 300 km
Prius: 12 L for 300 km
```

4. Answer in a comment: in the JS part, what did `tripFuel` return on a car **before** `calcConsumption`? And now?

## Rules

- `calcConsumption` and `tripFuel` are written **once**, as function declarations with `this: Car`.
- Inside them, only `this`: never `clio.` or `tucson.`.
- Every car has the type `Car`. The methods are shared, never written again.
- `compareCars` reads `consumption`, it never computes the formula.
- No `any`, no `!`. Round only in the messages (`toFixed`).

## Expected result

`tsc` prints nothing. **Console:**

```
5 7.6 4
true
Clio (5.0 L/100 km) is more efficient than Tucson (7.6 L/100 km)!
Prius (4.0 L/100 km) is more efficient than Clio (5.0 L/100 km)!
Clio and Logan use the same: 5.0 L/100 km.
Clio: 15 L for 300 km
Tucson: 22.8 L for 300 km
Prius: 12 L for 300 km
```

## Done when

- [ ] Task 1: the `this` error, `Car`, `this: Car`, and the "called alone" error
- [ ] Task 2: the missing-method error, the shared method, the 2 lines
- [ ] Task 3: the "possibly undefined" error, the check, and the 3 comparisons
- [ ] Task 4: `tripFuel` with `this: Car`, the error, `??`, the 3 lines, and the answer
- [ ] Rules: each formula written once, only `this` inside, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `findMostEfficient(...cars: Car[]): string` with a **rest parameter** ([TS_S05 §6](../../../../../ts/md/TS_S05.md#three-dots-in-the-parameter-list)): it returns the model with the smallest consumption, for 2 cars or 50. Call it with the 4 cars. What should it do with a car whose consumption is `undefined`?

## Hints

<details><summary>Task 1</summary>

A function declaration can be called on anything, so TypeScript doesn't know what `this` is: `any`, which `strict` refuses. `function calcConsumption(this: Car) { … }`: `this` is not a real parameter, it's gone in the compiled JavaScript ([TS_S11 §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind)). Called with nothing in front of it, `this` is `void`, not a `Car`.

</details>

<details><summary>Task 2</summary>

An object literal typed `Car` needs **all** the required properties, the method too. `clio.calcConsumption` is the function itself (no `()`): the same function value in every car. Inside it, `this` is the car **before the dot** in the call.

</details>

<details><summary>Task 3</summary>

`consumption` is optional: it only exists after the method ran ([TS_S02 §14](../../../../../ts/md/TS_S02.md#optional-properties)). After `if (car1.consumption === undefined || car2.consumption === undefined) { …; return; }`, both are numbers ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)).

</details>

<details><summary>Task 4</summary>

`this.consumption ?? this.calcConsumption()`: the right side only runs when the left side is `undefined` ([TS_S02 §15](../../../../../ts/md/TS_S02.md#the-fix-)). Compute it in this order: consumption × km ÷ 100 (another order can give `22.799999999999997`).

</details>
