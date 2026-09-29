# 16.04 — How the web works: requests and responses

> **Main topic:** the request-response model (client-server): a URL = protocol + domain (+ port) + resource; the 4 steps: DNS lookup, TCP/IP connection, HTTP request (start line with method + target + version, headers, body), HTTP response (status code + message, headers, body); status codes (200, 404, 403, 500); HTTP methods (GET, POST, PUT/PATCH, DELETE); a page = one request for the HTML, then one per asset — [JS_S16.md §4](../../../md/JS_S16.md#4-how-the-web-works-requests-and-responses)
> **Also uses:** `XMLHttpRequest` (S16 §3), DevTools Network tab
> **Time:** ~30 min · **Run:** start the API, open `index.html` with **Live Server**, DevTools → **Network** open

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Requests by name answer after **about 10 seconds**, on purpose.

## Goal

Look under the hood of an AJAX call: take URLs apart, follow the 4 steps, read real status codes, and inspect a real request and response in DevTools.

## Revise first (10 min)

- [S16 §4 How the Web Works](../../../md/JS_S16.md#4-how-the-web-works-requests-and-responses): the diagram, the details, the methods table, and the note about `localhost`.

## Starting point

- `index.html` / `style.css`: finished (the country page).
- `script.js`: `API`, `countriesContainer`, a finished `renderCountry(data)`, and one `// TODO Task N` marker per task. Most tasks are answers in comments.

## Tasks

### Task 1 — Take 3 URLs apart (in comments)

For each: the **protocol**, the **domain**, the **port** (written, or the default one), and the **resource**:

1. `http://localhost:5000/countries/v5/names.common/morocco`
2. `https://flags.restcountries.com/v5/svg/ma.svg`
3. `https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=34.02&longitude=-6.84`

For the 3rd one: what do you think the part after `?` is for?

### Task 2 — The 4 steps (in comments)

Describe the 4 steps for the **2nd** URL (the Moroccan flag) in your own words. Which step doesn't really happen for the 1st URL, and why?

### Task 3 — Status codes

With `XMLHttpRequest`, ask for `morocco` and for `atlantis`. In each `load` handler, log the country and `this.status`. For Morocco, also render the card:

```
atlantis → 404
morocco → 200
```

(The order can change.) Which one would make `fetch` fail **by itself**, later in this section? (Trick question: read §10.)

### Task 4 — Read a request in DevTools (in comments)

In the Network tab, click the `morocco` request. Write down:

- the **Request Method** and **Status Code**;
- the **Remote Address**: why `127.0.0.1`?
- one **request** header (for example `Accept` or `User-Agent`);
- the response headers `Content-Type` and `Access-Control-Allow-Origin`: what does each one tell the browser?
- the **Response** tab: is it JSON?

### Task 5 — One page, many requests (in comments)

Reload with the Network tab open (filter **All**). How many requests did the page make? List them: which one came first, which ones did the browser make by itself after reading the HTML, and which ones went to **another domain**?

### Task 6 — HTTP methods (in comments)

Pick the method for each action: read the list of countries · create a new café order · change a user's email · delete a comment · replace a whole product.

## Rules

- Task 3 uses `XMLHttpRequest` (like 16.03).

## Expected result

- Console: `morocco → 200` and `atlantis → 404` (any order, after ~10 s).
- Page: the Morocco card.
- Comments: Tasks 1, 2, 4, 5, 6 answered.

## Done when

- [ ] Task 1: 3 URLs taken apart
- [ ] Task 2: the 4 steps, and why `localhost` skips the real DNS lookup
- [ ] Task 3: 200 vs 404 from real requests
- [ ] Task 4: method, status, address, headers and body read in DevTools
- [ ] Task 5: the page's requests listed
- [ ] Task 6: 5 methods chosen

## Bonus (optional)

In the Network tab, right-click the `morocco` request → **Copy → Copy as cURL**, and paste it in a terminal. What comes back?

## Hints

<details><summary>Task 1</summary>

`https` uses port 443 and `http` port 80 when no port is written. The resource is everything after the domain (and port).

</details>

<details><summary>Task 5</summary>

The HTML comes first. Then the browser finds `style.css` and `script.js` in it and requests them; your code requests the API; the card's `<img>` requests a flag from `flags.restcountries.com`.

</details>
