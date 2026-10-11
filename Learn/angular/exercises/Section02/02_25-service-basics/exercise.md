# 02.25 — A First Service: Daily Habits

> **Main topic:** moving data and logic into a service, `@Injectable({ providedIn: 'root' })`, and injecting it through the constructor — [NG_S02_6.md §1](../../../md/NG_S02_6.md#1-why-services) · [§2](../../../md/NG_S02_6.md#2-creating-the-tasksservice) · [§3](../../../md/NG_S02_6.md#3-dependency-injection)
> **Also uses:** getters (S02.2 §6), `private` (S02.1 §4), `find` / `filter` / `forEach` (JS S11)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The habit tracker **already works**: you can tick habits, and the counter follows. But all the data and logic sit in the `HabitList` component. You move them into a `HabitsService`, let Angular give the component an instance of it, and keep the page working **exactly** as before. Then you add one feature on the service side. You train the first step of every bigger Angular app: lean components, and data in services.

## Revise first (10 min)

- [§1 Why Services?](../../../md/NG_S02_6.md#1-why-services) and [§2 Creating the TasksService](../../../md/NG_S02_6.md#2-creating-the-tasksservice): the file name, `private` data, public methods.
- [§3 Dependency Injection](../../../md/NG_S02_6.md#3-dependency-injection): the problem with `new`, the constructor parameter with its type, the `private` shortcut, `@Injectable`, and the **v22** notes.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)). Try it: tick a few habits and watch the counter.

- `src/app/habits/habit-list/habit-list.ts`: the `HabitList` component, with the `habits` array, a `doneCount` getter and an `onToggle(id)` method.
- `src/app/habits/habit-list/habit-list.html`: the counter and the list. You won't need to change it until Task 5.
- The CSS: finished (it also has a `.reset` class for Task 5).

## Tasks

### Task 1 — The service class

Create `src/app/habits/habits.service.ts` **by hand**, with an exported class `HabitsService`:

1. **Cut** the `habits` array from `HabitList` and paste it into the service, as a **`private`** property.
2. Write three methods with the logic from `HabitList`:

   | Method | Does |
   |---|---|
   | `getHabits()` | returns the array |
   | `getDoneCount()` | returns how many habits are done |
   | `toggleHabit(id: string)` | flips `done` for the habit with that id |

Don't decorate the class yet: that's Task 3.

### Task 2 — Ask for it in `HabitList`

1. In `HabitList`, delete the old `doneCount` getter and the body of `onToggle`.
2. Ask Angular for the service with a constructor parameter, using the `private` shortcut: `constructor(private habitsService: HabitsService) {}`.
3. Write two getters, `habits` and `doneCount`, that return what the service's methods return, and make `onToggle(id)` call `toggleHabit(id)`.

The template doesn't change: it still reads `habits` and `doneCount`. The build passes.

### Task 3 — Make it injectable

1. Reload the page: only the title shows. Open the **Console** and copy the error **code** and **message** into `answers.md`. Note that the **terminal** showed no error: this one only happens at runtime.
2. Fix it in the service, the way §3 does. The page works again, exactly like at the start.

### Task 4 — `private` means private

In `HabitList`, change the `habits` getter to read the array directly: `return this.habitsService.habits;`. Write the error **code** and **message** in `answers.md`, then undo it. That's why other code goes through the methods.

### Task 5 — A new feature, on the service side

Add a **Reset day** button under the list, with the class `reset`, that un-ticks every habit.

1. In the service: a method `resetDay()` that sets `done` to `false` on every habit (`forEach`).
2. In `HabitList`: a method `onResetDay()` that calls it. Bind it to the button.

## Rules

- `HabitList` keeps no data of its own: every habit comes from the service.
- `HabitList` never creates the service with `new`.
- The `habits` array is `private` in the service.
- Don't use `@Service()` or `inject()` in this exercise: `@Injectable` and the constructor.

## Expected result

| You do | Counter | Ticked habits |
|---|---|---|
| (start) | `1 of 4 done today` | Read 20 pages |
| tick **Drink 2 L of water** | `2 of 4 done today` | Drink 2 L of water, Read 20 pages |
| tick **Read 20 pages** | `1 of 4 done today` | Drink 2 L of water |
| tick **Walk 30 minutes** | `2 of 4 done today` | Drink 2 L of water, Walk 30 minutes |
| Reset day | `0 of 4 done today` | none |

A ticked habit has a green circle and a crossed-out name. The console shows no errors.

## Done when

- [ ] Task 1: `habits.service.ts` holds the private data and three methods
- [ ] Task 2: `HabitList` gets the service through its constructor, and its template is unchanged
- [ ] Task 3: the runtime error is written down and fixed with `@Injectable`
- [ ] Task 4: the `private` error is written down
- [ ] Task 5: **Reset day** works through the service
- [ ] Rules: no `new`, no data in the component

## Bonus (optional)

Write the constructor the **long** way from §3: a `private habitsService: HabitsService;` property, and a constructor that assigns its parameter to it. Does the app still work? Then go back to the short way. In `answers.md`, write what the `private` in front of the parameter does for you.

## Hints

<details><summary>Task 1</summary>

The methods are the code you cut from `HabitList`, with `this.habits` still pointing to the array (now in the service). `export class HabitsService { … }`, and no `@Component`: a service is just a class.

</details>

<details><summary>Task 2</summary>

Import `HabitsService` in `habit-list.ts` (the path goes up one folder: `../habits.service`). A getter can be one line: `get habits() { return this.habitsService.getHabits(); }`.

</details>

<details><summary>Task 3</summary>

Angular doesn't scan your files for services either. `Injectable` comes from `@angular/core`, and it's **executed** with a configuration object.

</details>

<details><summary>Task 5</summary>

`this.habits.forEach((habit) => { habit.done = false; });`. The click happens in `HabitList`, so Angular checks it and its template shows the new state.

</details>
