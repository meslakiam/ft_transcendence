# 09.15 — New Set Operations: Job skills matcher

> **Main topic:** the ES2025 Set methods that compare 2 sets and return a **new** Set: `intersection`, `union`, `difference`, `symmetricDifference`, plus the yes/no checks `isSubsetOf`, `isSupersetOf`, `isDisjointFrom` — [JS_S09.md §15](../../../md/JS_S09.md#15-new-set-operations)
> **Also uses:** Sets (S09 §14), spread (S09 §3), `Math.round` (S12 §2)
> **Time:** ~35 min · **Run:** open `index.html` in a recent Chrome → console (or `node script.js` with Node 22+)

## Goal

A job board compares the skills a job needs with the skills of a candidate. Each question a recruiter asks ("what matches?", "what's missing?", "what extra skills does she bring?") is **one** Set method. You answer all of them, compute a match score, and compare the new methods with the old "spread into a new Set" way.

## Revise first (10 min)

- [S09 §15 New Set Operations](../../../md/JS_S09.md#15-new-set-operations): the 6 methods on the food sets, and the old way for union.

## Starting point

- `script.js`: 3 Sets (`jobSkills`, `candidate`, `juniorSkills`) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — A helper

Write the arrow `list(set)`: it returns the values of any Set joined with `', '` (spread it into an array first). You'll use it in every log.

### Task 2 — Matching and missing

```
Matching: javascript, css, git
Missing: html, react
Extra: python, sql
```

- **Matching**: in the job **and** in the candidate
- **Missing**: needed by the job, not known by the candidate
- **Extra**: known by the candidate, not needed by the job

Write in a comment: for `difference`, does the order of the 2 Sets matter? Show it with Missing vs Extra.

### Task 3 — All, and only in one

```
All skills (7): javascript, html, css, git, react, python, sql
Only in one: html, react, python, sql
```

Then compute the same "All skills" count the **old** way, with spread and `new Set`:

```
Old-way union size: 7
```

### Task 4 — The match score

The score is the number of matching skills divided by the number of job skills, as a whole percentage:

```
Match: 60%
```

### Task 5 — Yes / no questions

```
Junior fits inside the job: true · job covers junior: true
Chef has nothing in common: true
```

- line 1: is every junior skill part of the job? Does the job contain every junior skill? (2 methods)
- line 2: a chef with the skills `'cooking'` and `'baking'`: does that Set share **nothing** with the job?

## Rules

- One Set method per question: no loops, no `filter`.
- The methods return new Sets: `jobSkills` and `candidate` never change.

## Expected result

```
Matching: javascript, css, git
Missing: html, react
Extra: python, sql
All skills (7): javascript, html, css, git, react, python, sql
Only in one: html, react, python, sql
Old-way union size: 7
Match: 60%
Junior fits inside the job: true · job covers junior: true
Chef has nothing in common: true
```

## Done when

- [ ] Task 1: `list(set)`
- [ ] Task 2: intersection and difference in both directions
- [ ] Task 3: union, symmetric difference, and the old way
- [ ] Task 4: the match score
- [ ] Task 5: 3 yes/no methods

## Bonus (optional)

Rank 3 candidates for the job by match score (make up 2 more Sets), and log them from best to worst: `Nadia 60% · Omar 80% · …` sorted. Which candidate would you call first, and which skills should they still learn?

## Hints

<details><summary>Task 2</summary>

`jobSkills.intersection(candidate)`, `jobSkills.difference(candidate)`, `candidate.difference(jobSkills)`. `a.difference(b)` = what's in `a` but not in `b`.

</details>

<details><summary>Task 3</summary>

`symmetricDifference` = in one of them but not in both. Old way: `new Set([...jobSkills, ...candidate]).size`.

</details>

<details><summary>Task 5</summary>

`juniorSkills.isSubsetOf(jobSkills)`, `jobSkills.isSupersetOf(juniorSkills)`, `chef.isDisjointFrom(jobSkills)`.

</details>
