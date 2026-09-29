# 16.02 — AJAX and APIs

> **Main topic:** **AJAX** = asking a web server for data asynchronously, without reloading the page; an **API** = software that other software can talk to (DOM API, Geolocation API, your own class's public methods, and "online" web APIs); data travels as **JSON** text (the X of AJAX, XML, is almost gone); **CORS** must be allowed by an API for a page to read its answers — [JS_S16.md §2](../../../md/JS_S16.md#2-ajax-and-apis)
> **Also uses:** destructuring (S09 §1–2), `JSON.parse` / `JSON.stringify`, the team's country API (S16 §23)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console; for Task 5, the country API must be running

## Goal

Before writing any AJAX call: know what an API is, turn a server's JSON text into a JavaScript object (and back), and look at the team's country API with your own eyes.

## Revise first (10 min)

- [S16 §2 AJAX and APIs](../../../md/JS_S16.md#2-ajax-and-apis): AJAX, the API table, XML vs JSON, CORS.
- [S16 §23 Our Own Country API](../../../md/JS_S16.md#23-our-own-country-api): the endpoints and the response shape.

## Starting point

- `script.js`: `moroccoJSON` (a real answer of the API, as a **string**), a small `cafe` object, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

`JSON.parse(text)` turns JSON text into a JS value; `JSON.stringify(value)` turns a JS value into JSON text.

## Tasks

### Task 1 — 4 kinds of APIs (in comments)

For each kind of API in the lesson's table, write one example **you already used** in this course (with the section): a DOM API method, the Geolocation API, the public interface of one of **your** classes (S14), and an online API.

### Task 2 — From JSON text to an object

```
typeof moroccoJSON: string · after JSON.parse: object
```

Keep the parsed value in `answer`.

### Task 3 — Read the answer

Destructure the first country out of `answer.data.objects`, then:

```
Morocco (Kingdom of Morocco) · capital Rabat · 3 neighbours: DZA, ESH, ESP
Countries in this answer: 1 · more pages: false
```

Why is the country inside an **array** (`objects`) even though there's only one?

### Task 4 — From an object to JSON text

```
Back to JSON: {"name":"Café Atlas","city":"Rabat","open":true} (string)
```

Then, in the console, try `JSON.parse("{'name': 'Atlas'}")`: why does it fail? (Look at the quotes in real JSON.)

### Task 5 — Explore the country API in the browser (in comments)

Start the API (from the repo root: `cd country && dotnet run`), then open these URLs in a browser tab and answer in comments:

1. `http://localhost:5000/countries/v5?limit=2` → how many countries does the API know in total (`meta.total`)? What's `more`?
2. `http://localhost:5000/countries/v5/names.common/morocco` → how long did it take? (The server waits about **10 seconds on purpose**, so you can see async code waiting.)
3. `http://localhost:5000/countries/v5/names.common/atlantis` → what does a "not found" answer look like? Open DevTools → Network: what's its **status code**?
4. In the lesson's words: what is **CORS**, and why does this API have it switched on? (Your page on Live Server runs on port 5500, the API on 5000.)

## Rules

- Tasks 2–4: `JSON.parse` / `JSON.stringify`, no string slicing.

## Expected result

```
typeof moroccoJSON: string · after JSON.parse: object
Morocco (Kingdom of Morocco) · capital Rabat · 3 neighbours: DZA, ESH, ESP
Countries in this answer: 1 · more pages: false
Back to JSON: {"name":"Café Atlas","city":"Rabat","open":true} (string)
```

## Done when

- [ ] Task 1: 4 API kinds with your own examples
- [ ] Task 2: JSON text parsed
- [ ] Task 3: nested data read with destructuring
- [ ] Task 4: an object turned into JSON, and the quotes rule
- [ ] Task 5: the API explored: total, delay, 404, CORS

## Bonus (optional)

Open `https://github.com/public-apis/public-apis` and find 2 free APIs with **CORS: Yes** that you'd like to use (for example weather or recipes). Write their names and one thing each can give you.

## Hints

<details><summary>Task 3</summary>

Array destructuring on `answer.data.objects` gives the first country. The capital is inside `capitals`, an array of objects.

</details>
