# JS Section 16 — Asynchronous JavaScript: Promises, Async/Await and AJAX (Quick Revision)

> Sources: my `Section-16-async/script.js` (+ my local countries API in `../../country/`), instructor's `16-Asynchronous/final/script.js`, `theory-lectures-v2.3.pdf` (slides p. 208–225 and 238).

**The section:** how JavaScript does things that take time — loading an image, waiting for a timer, asking a server for data — **without blocking** the page. We start with old-school AJAX (`XMLHttpRequest` + callbacks) and fall into **callback hell**, escape it with **promises** and the **Fetch API**, learn how the **event loop** runs it all on one thread, **build our own promises**, and finish with the modern way to consume them: **`async`/`await`**, `try...catch`, and the **promise combinators** (`Promise.all`, `race`, `allSettled`, `any`).

> **About the API:** the course's `restcountries.com/v2` URL is outdated, and the new restcountries **v5** API needs a subscription. So we created our own country API (`country/`), and all the code in these notes calls it at **`http://localhost:5000/countries/v5`**. Its answers look like `{ data: { objects: [...] } }` — see [§23](#23-our-own-country-api).

---


## Table of Contents

- [JS Section 16 — Asynchronous JavaScript: Promises, Async/Await and AJAX (Quick Revision)](#js-section-16--asynchronous-javascript-promises-asyncawait-and-ajax-quick-revision)
  - [Table of Contents](#table-of-contents)
  - [1. Synchronous vs Asynchronous Code](#1-synchronous-vs-asynchronous-code)
    - [Synchronous](#synchronous)
    - [Asynchronous](#asynchronous)
  - [2. AJAX and APIs](#2-ajax-and-apis)
    - [AJAX](#ajax)
    - [API](#api)
    - [XML vs JSON](#xml-vs-json)
    - [Choosing a free public API](#choosing-a-free-public-api)
  - [3. Our First AJAX Call: XMLHttpRequest](#3-our-first-ajax-call-xmlhttprequest)
  - [4. How the Web Works: Requests and Responses](#4-how-the-web-works-requests-and-responses)
  - [5. Welcome to Callback Hell](#5-welcome-to-callback-hell)
  - [6. Promises and the Fetch API](#6-promises-and-the-fetch-api)
    - [What is a promise?](#what-is-a-promise)
    - [The promise lifecycle](#the-promise-lifecycle)
  - [7. Consuming Promises](#7-consuming-promises)
  - [8. Chaining Promises](#8-chaining-promises)
  - [9. Handling Rejected Promises](#9-handling-rejected-promises)
  - [10. Throwing Errors Manually](#10-throwing-errors-manually)
  - [11. Challenge #1 — whereAmI (reverse geocoding)](#11-challenge-1--whereami-reverse-geocoding)
  - [12. The Event Loop: Asynchronous Behind the Scenes](#12-the-event-loop-asynchronous-behind-the-scenes)
    - [Review: the JavaScript runtime](#review-the-javascript-runtime)
    - [Walkthrough](#walkthrough)
  - [13. The Event Loop in Practice](#13-the-event-loop-in-practice)
  - [14. Building a Simple Promise](#14-building-a-simple-promise)
  - [15. Promisifying: setTimeout and the Geolocation API](#15-promisifying-settimeout-and-the-geolocation-api)
    - [setTimeout → `wait`](#settimeout--wait)
    - [Geolocation API → `getPosition`](#geolocation-api--getposition)
  - [16. Challenge #2 — Loading Images](#16-challenge-2--loading-images)
  - [17. Consuming Promises with Async/Await](#17-consuming-promises-with-asyncawait)
  - [18. Error Handling With try...catch](#18-error-handling-with-trycatch)
  - [19. Returning Values from Async Functions](#19-returning-values-from-async-functions)
  - [20. Running Promises in Parallel](#20-running-promises-in-parallel)
  - [21. Other Promise Combinators: race, allSettled and any](#21-other-promise-combinators-race-allsettled-and-any)
    - [`Promise.race`](#promiserace)
    - [`Promise.allSettled`](#promiseallsettled)
    - [`Promise.any`](#promiseany)
  - [22. Challenge #3 — loadNPause and loadAll](#22-challenge-3--loadnpause-and-loadall)
  - [23. Our Own Country API](#23-our-own-country-api)
    - [Why](#why)
    - [Endpoints](#endpoints)
    - [Response shape](#response-shape)
  - [24. Clean Asynchronous Code](#24-clean-asynchronous-code)
  - [25. Cheat Sheet](#25-cheat-sheet)

---

## 1. Synchronous vs Asynchronous Code

### Synchronous

```js
const p = document.querySelector('.p');
p.textContent = 'My name is Jonas!';
alert('Text set!');       // ⛔ BLOCKS — nothing below runs until the user clicks OK
p.style.color = 'red';
```

- **Most code is synchronous.**
- Synchronous code is executed **line by line**.
- Each line of code **waits** for the previous line to finish.
- 👎 **Long-running operations block code execution.**

The **thread of execution** is the part of the execution context that actually runs the code in the computer's CPU. Synchronous code runs on it one line after the other.

### Asynchronous

```js
const p = document.querySelector('.p');
setTimeout(function () {
  p.textContent = 'My name is Jonas!';   // ← runs AFTER the timer (5 s), after all other code
}, 5000);
p.style.color = 'red';                   // ← runs right away, does NOT wait 5 seconds
```

The timer runs in the **"background"**. The main code keeps going. When the timer finishes, the callback runs.

- Asynchronous code is executed **after a task that runs in the "background" finishes**.
- 👍 Asynchronous code is **non-blocking**.
- Execution **doesn't wait** for an asynchronous task to finish its work.
- **Asynchronous** = coordinating the behaviour of a program **over a period of time**.

⚠️ **Callback functions alone do NOT make code asynchronous!**

```js
[1, 2, 3].map(v => v * 2);   // has a callback, but it's 100% synchronous
```

⚠️ **`addEventListener` alone does NOT make code asynchronous either.** In this example the async part is setting `src` — the image loads in the background:

```js
const img = document.querySelector('.dog');
img.src = 'dog.jpg';                         // ← ASYNC: the image starts loading in the background
img.addEventListener('load', function () {   // callback runs after the image has loaded
  img.classList.add('fadeIn');
});
p.style.width = '300px';                     // runs right away, doesn't wait for the image
```

Other asynchronous examples: the **Geolocation API** and **AJAX calls**.

---

## 2. AJAX and APIs

### AJAX

**AJAX = Asynchronous JavaScript And XML.** It lets us talk to remote web servers in an **asynchronous** way — we can request data from web servers **dynamically**, without reloading the page.

```
   CLIENT (e.g. browser)  ── REQUEST (GET / POST / etc.) ──▶  WEB SERVER  (usually a web API)
          👩‍💻               ◀── RESPONSE (sending data back) ──       🌐
                                "Asking for some data 🇵🇹 🇫🇮 🇬🇭"
```

### API

**API = Application Programming Interface:** a piece of software that can be used by another piece of software, so that applications can **talk to each other**.

There are many types of APIs in web development:

| API | Example |
|---|---|
| DOM API | `document.querySelector(...)` |
| Geolocation API | `navigator.geolocation` |
| Own class API | the public methods of our own classes (section 14) |
| **"Online" API** | an application running on a server that receives requests for data and sends data back as a response |

When people just say **"API"**, they usually mean an **online API** (web API).

- We can **build our own** web API (back-end development, e.g. with Node.js — my `country/` server in §23 is a small one written in C#) or use **3rd-party** APIs.
- *"There is an API for everything"*: weather data, data about countries, flights, currency conversion, sending email or SMS, Google Maps… millions of possibilities.

### XML vs JSON

The "X" in AJAX stands for **XML**, an old data format. Almost **no API uses XML anymore** — today it's **JSON** (basically a JavaScript object converted to a string). The name AJAX just stayed.

### Choosing a free public API

Jonas picks APIs from the `public-apis` repo on GitHub. Look at the **CORS** column: we need **"Yes"** (or maybe "Unknown"). **CORS = Cross-Origin Resource Sharing** — without it, the browser won't let our code read the data from a 3rd-party API (more in §23).

---

## 3. Our First AJAX Call: XMLHttpRequest

`XMLHttpRequest` is the **old-school** way of doing AJAX. We learn it because it shows how AJAX used to work with events and callbacks — and you may meet it in old code.

```js
const countriesContainer = document.querySelector('.countries');

const getCountryData = function (country) {
  const request = new XMLHttpRequest();
  request.open('GET', `http://localhost:5000/countries/v5/names.common/${country}`);  // 1. method + URL
  request.send();                                                                     // 2. send it (async!)

  // 3. wait for the 'load' event — fires when the data has arrived
  request.addEventListener('load', function () {
    const [data] = JSON.parse(this.responseText).data.objects;   // this = request; the data is a JSON string
    console.log(data);

    const html = `
  <article class="country">
    <img class="country__img" src="${data.flag.url_svg}" />
    <div class="country__data">
      <h3 class="country__name">${data.names.common}</h3>
      <h4 class="country__region">${data.region}</h4>
      <p class="country__row"><span>👫</span>${(+data.population / 1000000).toFixed(1)} people</p>
      <p class="country__row"><span>🗣️</span>${data.languages[0].name}</p>
      <p class="country__row"><span>💰</span>${data.currencies[0].name}</p>
    </div>
  </article>
  `;
    countriesContainer.insertAdjacentHTML('beforeend', html);
    countriesContainer.style.opacity = 1;
  });
};

getCountryData('portugal');
getCountryData('united states');
getCountryData('germany');
```

- We **can't** write `const data = request.send()` — the result isn't there yet. We **register a callback** on the `load` event instead.
- `this.responseText` is a **JSON string** → `JSON.parse(...)`. The countries are in the **array** `data.objects` → destructure `const [data] = ....data.objects`.
- Inside a **regular function** handler, `this` is the `request` itself.
- The 3 calls run **in parallel**. The cards appear in the order the **responses arrive** — this can change on every reload. If we need a fixed order (e.g. a neighbour only *after* its country), we must **chain** the requests → §5.

> **My version** moves the handler into its own function and gives it the request as `this` with `.call()`. It also renders neighbours recursively, up to `maxNeighbors` levels deep, looking them up by their 3-letter code:
>
> ```js
> function getCountryData(country, maxNeighbors = 2, neighborCount = 0, searchBy = 'names.common') {
>   const request = new XMLHttpRequest();
>   request.open('GET', `http://localhost:5000/countries/v5/${searchBy}/${country}`);
>   request.send();
>
>   request.addEventListener('load', () => {
>     renderResponseHandler.call(request, country, maxNeighbors, neighborCount);  // this = request
>   });
> }
>
> function renderResponseHandler(country, maxNeighbors, neighborCount) {
>   const [response] = JSON.parse(this.responseText).data.objects;
>   if (!response) return;
>   countriesContainer.insertAdjacentHTML('beforeend', getCountryHtml(response));
>   countriesContainer.style.opacity = 1;
>   if (neighborCount < maxNeighbors)
>     response.borders.forEach(n => getCountryData(n, maxNeighbors, neighborCount + 1, 'codes.alpha_3'));
> }
> ```

---

## 4. How the Web Works: Requests and Responses

**Request-response model** (or **client-server architecture**): the client sends a **request**, the server sends back a **response**.

What happens when we access `https://restcountries.eu/rest/v2/alpha/PT`:

```
URL:   https://      restcountries.eu      /rest/v2/alpha/PT
       Protocol       Domain name           Resource
       (HTTP/HTTPS)

 ① DNS LOOKUP     CLIENT asks a DNS server: "what is the real address of restcountries.eu?"
                  → https://104.27.142.889:443        (IP address + port: 443 = HTTPS default, 80 = HTTP)

 ② TCP/IP         a TCP/IP socket connection is opened between client and server
                  (kept open during the whole transfer)

 ③ HTTP REQUEST   GET /rest/v2/alpha/PT HTTP/1.1     ← start line: HTTP method + request target + HTTP version
                  Host: www.google.com               ← request headers (many different possibilities)
                  User-Agent: Mozilla/5.0
                  Accept-Language: en-US
                  <BODY>                             ← request body (only when SENDING data, e.g. POST)

 ④ HTTP RESPONSE  HTTP/1.1 200 OK                    ← start line: HTTP version + status code + status message
                  Date: Fri, 18 Jan 2021             ← response headers
                  Content-Type: text/html
                  Transfer-Encoding: chunked
                  <BODY>                             ← response body (most responses) — e.g. our JSON
```

**Details:**

- **DNS** = like a phone book for the web: it converts the **domain name** into the server's **real IP address**. This happens through your internet provider.
- **TCP** breaks the request and response into many small **packets** and puts them back together at the destination. **IP** sends and **routes** those packets through the internet (packets can take different routes). Together they're the communication protocols of the web.
- **HTTP** = the protocol that lets client and server talk, by sending **requests** and **responses**.
- **HTTPS** = HTTP **encrypted** with **TLS/SSL**. Otherwise the same logic.
- **Status codes:** `200 OK` · `404 Not Found` · `403 Forbidden` · `500` = server error…

| HTTP method | Use |
|---|---|
| `GET` | get (read) data |
| `POST` | send data (has a body) |
| `PUT` / `PATCH` | modify data |
| `DELETE` | delete data |

**Loading a whole web page:** the first request gets the **HTML**. The browser scans it for assets (JS, CSS, images…) and sends **one new request per file**. Many of them can be downloaded at the same time. When everything is there, the page is rendered.

> **With our own API** (`http://localhost:5000/countries/v5/names.common/portugal`): protocol `http`, domain `localhost` + port `5000`, resource `/countries/v5/names.common/portugal`. There's no real DNS lookup: `localhost` always means **this computer** (`127.0.0.1`), so the request never leaves your machine.

---

## 5. Welcome to Callback Hell

To show the neighbour **after** its country, the second AJAX call must start **inside** the callback of the first — **callbacks nested in callbacks**:

```js
const renderCountry = function (data, className = '') {
  const html = `
  <article class="country ${className}">
    <img class="country__img" src="${data.flag.url_svg}" />
    <div class="country__data">
      <h3 class="country__name">${data.names.common}</h3>
      <h4 class="country__region">${data.region}</h4>
      <p class="country__row"><span>👫</span>${(+data.population / 1000000).toFixed(1)} people</p>
      <p class="country__row"><span>🗣️</span>${data.languages[0].name}</p>
      <p class="country__row"><span>💰</span>${data.currencies[0].name}</p>
    </div>
  </article>
  `;
  countriesContainer.insertAdjacentHTML('beforeend', html);
  countriesContainer.style.opacity = 1;
};

const getCountryAndNeighbour = function (country) {
  // AJAX call country 1
  const request = new XMLHttpRequest();
  request.open('GET', `http://localhost:5000/countries/v5/names.common/${country}`);
  request.send();

  request.addEventListener('load', function () {
    const [data] = JSON.parse(this.responseText).data.objects;
    renderCountry(data);                    // Render country 1

    const [neighbour] = data.borders;       // Get neighbour country (2) — a 3-letter code, e.g. 'CAN'
    if (!neighbour) return;

    // AJAX call country 2 — INSIDE the first callback
    const request2 = new XMLHttpRequest();
    request2.open('GET', `http://localhost:5000/countries/v5/codes.alpha_3/${neighbour}`);
    request2.send();

    request2.addEventListener('load', function () {
      const [data2] = JSON.parse(this.responseText).data.objects;
      renderCountry(data2, 'neighbour');
    });
  });
};

getCountryAndNeighbour('united states');
```

A neighbour of the neighbour would need a 3rd level, and so on. Same thing with timers:

```js
setTimeout(() => {
  console.log('1 second passed');
  setTimeout(() => {
    console.log('2 seconds passed');
    setTimeout(() => {
      console.log('3 second passed');
      setTimeout(() => {
        console.log('4 second passed');
      }, 1000);
    }, 1000);
  }, 1000);
}, 1000);
```

**Callback hell** = a lot of nested callbacks, to run asynchronous tasks **in sequence**. You can spot it by the **triangle shape** of the code.

- 👎 Code that's **hard to understand** and **hard to reason about** → more **bugs**, and worse code.
- Solution since ES6: **promises** (§6).

> **My version** avoids the pyramid with **recursion** — each timer schedules the next one:
>
> ```js
> function myTimeoutCallback(maxTime, timePassed = 1) {
>   if (timePassed > maxTime) return;
>   setTimeout(() => {
>     console.log(`${timePassed} second passed`);
>     myTimeoutCallback(maxTime, timePassed + 1);
>   }, 1000);
> }
> myTimeoutCallback(10);
> ```
>
> When the steps are different (country → neighbour), each step can be its own named function, called from the callback of the previous step. That avoids the pyramid too. Promises make it simpler: all the steps in one flat chain, and one `.catch` for every error.

---

## 6. Promises and the Fetch API

The modern way to make AJAX calls is the **Fetch API**:

```js
const request = fetch('http://localhost:5000/countries/v5/names.common/portugal');
console.log(request);   // Promise {<pending>}   ← fetch immediately returns a PROMISE
```

`fetch(url)` makes a `GET` request. A 2nd argument (an **options** object) sets the method, headers, body… For example, an API that needs a key (like restcountries v5) gets it in the headers:

```js
fetch(url, {
  headers: { Authorization: 'Bearer <API_KEY>' },
});
```

Our own API needs no key, so the URL is enough.

### What is a promise?

- **Promise:** an object that is used as a **placeholder for the future result of an asynchronous operation**.
- Less formal: **a container for an asynchronously delivered value**.
- Even less formal: **a container for a future value** (example: the response from an AJAX call).

**Lottery ticket analogy** 🎟️
- 🤞 I buy a lottery ticket (the promise) **right now**.
- 🔮 The lottery draw happens **asynchronously**.
- 💰 If I got the correct outcome, I receive money, **because it was promised**.

**Why promises?**
- We **no longer need to rely on events and callbacks** passed into asynchronous functions to handle asynchronous results.
- Instead of **nesting** callbacks, we can **chain** promises for a sequence of asynchronous operations → **escaping callback hell** 🎉

### The promise lifecycle

```
                 ASYNC TASK 🔮
   PENDING  ─────────────────────▶  SETTLED
   (before the future value              │  (the async task has finished)
    is available) 🎟️             ┌───────┴────────┐
                                  ▼                ▼
                              FULFILLED 💰      REJECTED 💩
                        success! the value     an error
                        is now available       happened
```

- A promise is **settled only once**. After that its state **can never change** — it stays fulfilled or rejected forever.
- We can **handle** these different states in our code.
- **Build** a promise vs **consume** a promise: the Fetch API **builds** the promise and gives it to us; we **consume** it. Most of the time we consume promises (§7). Building our own comes in §14.

---

## 7. Consuming Promises

```js
const getCountryData = function (country) {
  fetch(`http://localhost:5000/countries/v5/names.common/${country}`)
    .then(function (response) {
      console.log(response);
      return response.json();        // ← also async → returns a NEW promise
    })
    .then(function (data) {
      console.log(data);             // { data: { objects: [ {...} ], meta: {...} } }
      renderCountry(data.data.objects[0]);
    });
};

// same, shorter:
const getCountryData = function (country) {
  fetch(`http://localhost:5000/countries/v5/names.common/${country}`)
    .then(response => response.json())
    .then(data => renderCountry(data.data.objects[0]));
};
getCountryData('portugal');
```

- **`.then(callback)`** — the callback runs **as soon as the promise is fulfilled**. It receives **one argument: the fulfilled value** (here the `Response` object).
- The data is **not** directly in the response. It's in `response.body`, which is a **`ReadableStream`**. To read it we call **`response.json()`** — which is **also asynchronous** and returns **another promise**. So we **return** it and handle it with **another `.then`**.

| `Response` property | Meaning |
|---|---|
| `response.ok` | `true` when the status is 200–299 |
| `response.status` | status code: `200`, `404`, `403`… |
| `response.body` | `ReadableStream` → read it with `response.json()` |
| `response.headers` | the response headers |

> **My version (fetch)** also renders neighbours recursively and keeps a list `renderdCountries` so a country isn't rendered twice. Two weak spots: the list stores the **search value** (`'morocco'` vs its code `'MAR'`), so the same country found once by name and once by code counts as two different ones. And the check only happens **when the response arrives**, so two requests for the same country can already be flying at the same time.

---

## 8. Chaining Promises

**`.then()` always returns a new promise.** Whatever the callback **returns** becomes the **fulfilled value** of that new promise. If the callback returns a **promise**, the next `.then` **waits** for it.

```js
const getCountryData = function (country) {
  // Country 1
  fetch(`http://localhost:5000/countries/v5/names.common/${country}`)
    .then(response => response.json())
    .then(data => {
      const [country1] = data.data.objects;
      renderCountry(country1);
      const neighbour = country1.borders[0];
      if (!neighbour) return;

      // Country 2 — RETURN the promise, don't consume it here
      return fetch(`http://localhost:5000/countries/v5/codes.alpha_3/${neighbour}`);
    })
    .then(response => response.json())             // runs when the neighbour's response arrives
    .then(data => renderCountry(data.data.objects[0], 'neighbour'));
};
```

A **flat chain** instead of a nested pyramid: neighbour of the neighbour = just 2 more `.then`s at the end.

> **Warning!** Don't consume the new promise *inside* the `.then`:
> ```js
> // ❌ callback hell again
> return fetch(url2).then(res => res.json()).then(data => ...);   // nested inside the 1st .then
> // ✅ return the promise, and handle it OUTSIDE, with the next .then of the main chain
> return fetch(url2);
> ```

⚠️ **Bug in my version** (the neighbours part of `getCountryData`): I build an array of fetch promises and return **the array**. An array is not a promise, so the next `.then` gets it immediately. Then I consume each promise **inside** that `.then` with its own nested `.then` chain — exactly the nesting the warning above talks about:

```js
.then(neighborPromises => {
  neighborPromises.forEach(promise => {
    promise.then(response => response.json())            // ← not returned: the outer chain
      .then(data => renderCountry(data.data.objects[0])); //   doesn't wait for it and its
  });                                                     //   .catch never sees its errors
})
.catch(err => renderError(`${err.message}.`));
```

- A failed neighbour becomes an **"Uncaught (in promise)"** error — `renderError` is never called.
- `response.ok` is not checked for neighbours: on a 404 the body is `{ errors: [...] }`, so `data.data.objects` throws a `TypeError`.

Fix — return **one** promise for all the neighbours with `Promise.all` (§20):

```js
.then(data => {
  const [country] = data.data.objects;
  renderCountry(country);
  return Promise.all(
    country.borders.map(code => getJSON(`http://localhost:5000/countries/v5/codes.alpha_3/${code}`))
  );
})
.then(neighbours => neighbours.forEach(d => renderCountry(d.data.objects[0], 'neighbour')))
.catch(err => renderError(`${err.message}.`));
```

(`Promise.all` rejects if **one** neighbour fails; use `Promise.allSettled` to still show the ones that worked.)

---

## 9. Handling Rejected Promises

**The promise returned by `fetch` only rejects when there's no internet connection** (a network error). To test it: DevTools → Network → throttling **"Offline"**, then trigger the call. That's why Jonas moves the call into a **button click** — with "Offline", reloading the page wouldn't work at all.

**Way 1 — a 2nd callback in `.then`:**

```js
fetch(url).then(
  response => response.json(),
  err => alert(err)             // called when the promise is REJECTED
);
```

👎 We'd have to add one to **every** `.then` of the chain.

**Way 2 — `.catch()` at the end of the chain ✅:**

```js
const getCountryData = function (country) {
  fetch(`http://localhost:5000/countries/v5/names.common/${country}`)
    .then(response => response.json())
    .then(data => {
      const [country1] = data.data.objects;
      renderCountry(country1);
      const neighbour = country1.borders[0];
      if (!neighbour) return;
      return fetch(`http://localhost:5000/countries/v5/codes.alpha_3/${neighbour}`);
    })
    .then(response => response.json())
    .then(data => renderCountry(data.data.objects[0], 'neighbour'))
    .catch(err => {
      console.error(`${err} 💥💥💥`);
      renderError(`Something went wrong 💥💥 ${err.message}. Try again!`);
    })
    .finally(() => {
      countriesContainer.style.opacity = 1;
    });
};

const renderError = function (msg) {
  countriesContainer.insertAdjacentText('beforeend', msg);
  countriesContainer.style.opacity = 1;
};
```

- Errors **propagate down the chain** until they're caught. **One `.catch` at the end handles errors from anywhere in the chain.**
- `err` is a real JavaScript **`Error` object** → `err.message` has the text.
- Without any `.catch`, the console shows **"Uncaught (in promise)"**.
- **`.finally(callback)`** — runs **always**, whether the promise was fulfilled or rejected. Use it for things that must happen in both cases, e.g. **hiding a loading spinner**. (`.catch` also returns a promise — that's why `.finally` can come after it.)
- In real apps, don't just log the error — **show the user** a message.

> **My version** of `renderError` uses its own `.error` bar at the top of the page: sets `textContent`, shows it (`opacity = 1`), and hides it again after 10 s with `setTimeout`.

---

## 10. Throwing Errors Manually

**Problem:** for a country that doesn't exist, the server answers **404** — but **`fetch` still fulfills!** (only a network failure rejects). `response.ok` is `false` and `response.json()` gives the server's error object (`{ errors: [...] }` from our API). The chain continues and crashes later with a confusing error like *"Cannot read properties of undefined (reading 'objects')"*.

**Fix:** check `response.ok` and **throw** our own error:

```js
fetch(`http://localhost:5000/countries/v5/names.common/${country}`)
  .then(response => {
    console.log(response);
    if (!response.ok)
      throw new Error(`Country not found (${response.status})`);
    return response.json();
  })
```

**Throwing an error inside a `.then` callback immediately rejects the promise returned by that `.then`.** The rejection propagates down to `.catch`, **skipping** all the `.then`s in between.

Checking `ok` and parsing JSON is needed every time → a **helper function** (DRY):

```js
const getJSON = function (url, errorMsg = 'Something went wrong') {
  return fetch(url).then(response => {
    if (!response.ok) throw new Error(`${errorMsg} (${response.status})`);
    return response.json();
  });
};

const getCountryData = function (country) {
  // Country 1
  getJSON(`http://localhost:5000/countries/v5/names.common/${country}`, 'Country not found')
    .then(data => {
      const [country1] = data.data.objects;
      renderCountry(country1);
      const neighbour = country1.borders[0];

      if (!neighbour) throw new Error('No neighbour found!');   // e.g. australia (an island)

      // Country 2
      return getJSON(`http://localhost:5000/countries/v5/codes.alpha_3/${neighbour}`, 'Country not found');
    })
    .then(data => renderCountry(data.data.objects[0], 'neighbour'))
    .catch(err => {
      console.error(`${err} 💥💥💥`);
      renderError(`Something went wrong 💥💥 ${err.message}. Try again!`);
    })
    .finally(() => {
      countriesContainer.style.opacity = 1;
    });
};

btn.addEventListener('click', function () {
  getCountryData('portugal');
});
```

> Our API always sends `borders` as an array (empty `[]` for islands like Australia), so `borders[0]` is just `undefined` there and the `'No neighbour found!'` check catches it. With an API that leaves the property out, use `borders?.[0]`.

> **Good practice:** throw errors manually whenever something is wrong but the promise wouldn't reject by itself (404, 403, no data…). Then **one** `.catch` handles every problem the same way.

> **My version** does the same check with my own message: `throw new Error(`Country: "${country}" not found (${response.status})`)`. `getCountryData('wrongCountry')` → my server answers 404 → `.catch` → the error bar shows *Country: "wrongCountry" not found (404).*

---

## 11. Challenge #1 — whereAmI (reverse geocoding)

**Task:** `whereAmI(lat, lng)` renders a country **only from GPS coordinates**.
1. **Reverse geocoding** = turn coordinates into a meaningful place (city, country), with `https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lng}` — using `fetch` and promises (not `getJSON`).
2. Log *"You are in Berlin, Germany"*.
3. `.catch` at the end, log errors.
4. The API limits requests per second → error **403**. `fetch` does **not** reject for that → throw your own error.
5. Use the country from the result to call the countries API and render it.

Test coordinates: `52.508, 13.381` · `19.037, 72.873` · `-33.933, 18.474`.

```js
const whereAmI = function (lat, lng) {
  fetch(`https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lng}`)
    .then(res => {
      if (!res.ok) throw new Error(`Problem with geocoding ${res.status}`);
      return res.json();
    })
    .then(data => {
      console.log(data);
      console.log(`You are in ${data.city}, ${data.countryName}`);
      return fetch(`http://localhost:5000/countries/v5/codes.alpha_2/${data.countryCode}`);
    })
    .then(res => {
      if (!res.ok) throw new Error(`Country not found (${res.status})`);
      return res.json();
    })
    .then(data => renderCountry(data.data.objects[0]))
    .catch(err => console.error(`${err.message} 💥`));
};

whereAmI(52.508, 13.381);    // Berlin → DE
whereAmI(19.037, 72.873);    // Mumbai → IN
whereAmI(-33.933, 18.474);   // Cape Town → ZA
```

> The instructor's code searches the countries API by **name** with `data.country` — a field of the old geocoding API shown in the videos. BigDataCloud gives `countryName` and **`countryCode`** (2 letters, e.g. `'DE'`). A code is exact, so we look it up with our API's `codes.alpha_2` endpoint. Check the logged object, as the task says.

> Not in my `script.js` yet.

---

## 12. The Event Loop: Asynchronous Behind the Scenes

### Review: the JavaScript runtime

**Concurrency model** = how JavaScript handles **multiple tasks happening at the same time**.

```
┌──────────────────── RUNTIME IN THE BROWSER ────────────────────┐   "container" with all the pieces
│  ┌──── JS ENGINE ────┐         ┌──────── WEB APIs ────────┐     │   needed to run JS code
│  │  HEAP  CALL STACK │         │ DOM  Timers  Fetch API … │     │   ← APIs provided TO the engine
│  └───────────────────┘         └──────────────────────────┘     │
│                  ⟲ EVENT LOOP     CALLBACK QUEUE: [click][timer][data] …
└─────────────────────────────────────────────────────────────────┘
```

| Piece | Role |
|---|---|
| **Heap** | where objects are stored in memory |
| **Call stack** | where code is actually executed — **only ONE thread of execution. No multitasking!** |
| **Web APIs** | DOM, timers, Fetch API, geolocation… — **where asynchronous tasks run** |
| **Callback queue** | ready-to-be-executed callback functions (coming from events, timers…) |
| **Microtasks queue** | like the callback queue, but for callbacks related to **promises**. **Has priority** over the callback queue! |
| **Event loop** | sends callbacks from the queues to the call stack. Decides **when** each callback is executed: **orchestration** |

🤔 **How can asynchronous code run in a non-blocking way if there's only one thread of execution in the engine?**

### Walkthrough

```js
el = document.querySelector('img');
el.src = 'dog.jpg';
el.addEventListener('load', () => {
  el.classList.add('fadeIn');
});

fetch('https://someurl.com/api')
  .then(res => console.log(res));

// More code...
```

1. The global execution context runs line by line. `querySelector` is normal synchronous code.
2. `el.src = 'dog.jpg'` → the image starts loading. If it loaded **in the call stack**, it would **block** everything 👎. So it loads in the **Web APIs environment** — outside the engine.
3. `addEventListener('load', cb)` → the callback is **registered in the Web APIs environment** and waits there for the `load` event.
4. `fetch(...)` → the data is fetched in the **Web APIs environment** too. `.then(cb)` registers the callback on that promise.
5. "More code…" runs. The global context finishes, the call stack is empty.
6. The image finishes loading → its callback is put in the **callback queue** (a to-do list of callbacks waiting to run).
7. **Event loop:** it looks at the call stack. **When the stack is empty**, it takes the first callback from the queue and puts it on the stack to run. Each time this happens = an **event loop tick**.
8. The data arrives → the **promise callback** goes to the **microtasks queue**, not the callback queue. Before the event loop takes the next callback from the callback queue, **all** waiting microtasks run first.

**Key points:**

- **So JS is async thanks to the runtime:** the engine itself has **no sense of time**. The slow work happens in the Web APIs; the **event loop** decides what runs next. The engine only runs the code it's given.
- **Timers are not exact.** A 5-second timer puts its callback in the queue after 5 s — but if other callbacks are waiting, it waits too. The delay is a **minimum**, not a guarantee.
- **DOM events** work the same way: the event itself isn't async, but its callback goes through the callback queue.
- **Microtasks can starve the callback queue:** if microtasks keep adding new microtasks, the callback queue never gets a turn.

> The callback queue is also called the **task queue** (or macrotask queue) in other docs.

---

## 13. The Event Loop in Practice

```js
console.log('Test start');
setTimeout(() => console.log('0 sec timer'), 0);
Promise.resolve('Resolved promise 1').then(res => console.log(res));

Promise.resolve('Resolved promise 2').then(res => {
  for (let i = 0; i < 1000000000; i++) {}   // slow microtask
  console.log(res);
});

console.log('Test end');
```

Output:

```
Test start            ← synchronous code first
Test end
Resolved promise 1    ← microtasks queue (priority)
Resolved promise 2    ← after the long loop…
0 sec timer           ← callback queue — LAST, even though it was a "0 second" timer
```

- Code **outside** callbacks runs first (it's synchronous).
- The timer and the promises settle at the "same" moment — but the promise callbacks are **microtasks**, so they win.
- The slow microtask **delays the 0-second timer** by as long as the loop takes → **you can't do high-precision things with timers**.
- `Promise.resolve(value)` creates a promise that is **immediately fulfilled** (§14).

> **My experiment** — recursive timers vs recursive promises:
>
> ```js
> function runTimer(maxRun, runCount = 0) {
>   if (maxRun <= runCount) return;
>   setTimeout(() => {
>     console.log(`0 sec timer ${runCount + 1}`);
>     runTimer(maxRun, runCount + 1);
>   }, 0);
> }
>
> function runPromise(maxRun, runCount = 0) {
>   if (maxRun <= runCount) return;
>   Promise.resolve(`resolve promise ${runCount + 1}`).then(res => {
>     console.log(res);
>     runPromise(maxRun, runCount + 1);
>   });
> }
>
> runTimer(100);
> runPromise(100);
> ```
>
> Called together, **all 100** "resolve promise" lines print **before** "0 sec timer 1": each microtask adds the next microtask, and the microtasks queue is emptied completely before the event loop takes one callback from the callback queue. That's the **starvation** from §12. The timers print one per tick after that. (Also: browsers make nested timers wait at least ~4 ms after about 5 levels, so `0` is never really 0.)

---

## 14. Building a Simple Promise

```js
const lotteryPromise = new Promise(function (resolve, reject) {
  console.log('Lottery draw is happening 🔮');     // runs IMMEDIATELY
  setTimeout(function () {
    if (Math.random() >= 0.5) {
      resolve('You WIN 💰');                         // → FULFILLED with this value
    } else {
      reject(new Error('You lost your money 💩'));   // → REJECTED with this error
    }
  }, 2000);
});

lotteryPromise.then(res => console.log(res)).catch(err => console.error(err));
```

- `new Promise(executor)` — the **executor** function gets 2 functions: **`resolve`** and **`reject`**.
- The executor runs **immediately** (synchronously) when the promise is created. It should contain the **asynchronous behaviour** that will eventually produce a value.
- **`resolve(value)`** → marks the promise **fulfilled**; `value` is what `.then` receives.
- **`reject(reason)`** → marks it **rejected**; `reason` is what `.catch` receives. Pass an **`Error` object**, not just a string — you get `.message` and a stack trace.
- Only the **first** `resolve`/`reject` call counts (a promise settles once).

**Already-settled promises** (static methods):

```js
Promise.resolve('abc').then(x => console.log(x));                    // fulfilled right away
Promise.reject(new Error('Problem!')).catch(x => console.error(x));   // rejected right away
```

Their callbacks still go through the **microtasks queue** — they run after the current synchronous code.

> **My version** rejects with a plain string (`reject('you lost your money')`) — better `new Error(...)`. And it fails when **any** of 4 `Math.random() < 0.5` checks is true, so winning needs all 4 to miss: a **1 in 16** chance (6.25%), not 50% 😄

---

## 15. Promisifying: setTimeout and the Geolocation API

**Promisifying** = converting callback-based asynchronous behaviour into **promise-based** behaviour. This is the main reason to build promises ourselves.

### setTimeout → `wait`

```js
const wait = function (seconds) {
  return new Promise(function (resolve) {    // a timer can't fail → no reject needed
    setTimeout(resolve, seconds * 1000);
  });
};

wait(1)
  .then(() => {
    console.log('1 second passed');
    return wait(1);                          // return the next promise → flat chain
  })
  .then(() => {
    console.log('2 second passed');
    return wait(1);
  })
  .then(() => {
    console.log('3 second passed');
    return wait(1);
  })
  .then(() => console.log('4 second passed'));
```

Same result as the callback-hell pyramid in §5, but **flat**. My version is the same `wait` written as an arrow function:

```js
function wait(seconds) {
  return new Promise(resolve => setTimeout(resolve, seconds * 1000));
}
```

### Geolocation API → `getPosition`

`navigator.geolocation.getCurrentPosition(success, error)` takes **2 callbacks**: one for the position, one for the error. `resolve` and `reject` have exactly that shape, so we pass them in directly:

```js
const getPosition = function () {
  return new Promise(function (resolve, reject) {
    // navigator.geolocation.getCurrentPosition(
    //   position => resolve(position),
    //   err => reject(err)
    // );
    navigator.geolocation.getCurrentPosition(resolve, reject);   // same thing, shorter
  });
};

const whereAmI = function () {
  getPosition()
    .then(pos => {
      const { latitude: lat, longitude: lng } = pos.coords;
      return fetch(`https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lng}`);
    })
    .then(res => {
      if (!res.ok) throw new Error(`Problem with geocoding ${res.status}`);
      return res.json();
    })
    .then(data => {
      console.log(`You are in ${data.city}, ${data.countryCode}`);
      return fetch(`http://localhost:5000/countries/v5/codes.alpha_2/${data.countryCode}`);
    })
    .then(res => {
      if (!res.ok) throw new Error(`Country not found (${res.status})`);
      return res.json();
    })
    .then(data => renderCountry(data.data.objects[0]))
    .catch(err => console.error(`${err.message} 💥`));
};

btn.addEventListener('click', whereAmI);
```

> The instructor searches by **name** with the 2-letter code (`/name/${data.countryCode}`), which can match the wrong country. A code needs a **code** endpoint: `codes.alpha_2` in our API.

> Not in my `script.js` yet (my `whereAmI` takes a country name — §17).

---

## 16. Challenge #2 — Loading Images

**Task:**
1. `createImage(imgPath)` returns a promise: create an `<img>`, set `src`. On `load` → append it to `.images` and **resolve with the image element**. On `error` → **reject**.
2. Consume it with `.then` + an error handler.
3. After the image loads, `wait(2)`.
4. Hide the image (`display = 'none'`), load a 2nd image (keep the current one in a **global variable**).
5. After it loads, `wait(2)` again.
6. Hide the current image.

Test: images in `img/`. Test the error with a wrong path. DevTools Network → **"Fast 3G"**, otherwise the images load too fast to see.

```js
const imgContainer = document.querySelector('.images');

const createImage = function (imgPath) {
  return new Promise(function (resolve, reject) {
    const img = document.createElement('img');
    img.src = imgPath;

    img.addEventListener('load', function () {
      imgContainer.append(img);
      resolve(img);
    });

    img.addEventListener('error', function () {
      reject(new Error('Image not found'));
    });
  });
};

let currentImg;

createImage('img/img-1.jpg')
  .then(img => {
    currentImg = img;
    console.log('Image 1 loaded');
    return wait(2);
  })
  .then(() => {
    currentImg.style.display = 'none';
    return createImage('img/img-2.jpg');
  })
  .then(img => {
    currentImg = img;
    console.log('Image 2 loaded');
    return wait(2);
  })
  .then(() => {
    currentImg.style.display = 'none';
  })
  .catch(err => console.error(err));
```

The global `currentImg` is needed because each `.then` callback only sees **its own** argument — `wait(2)` fulfills with `undefined`, not with the image.

> Not in my `script.js` yet.

---

## 17. Consuming Promises with Async/Await

**ES2017.** A nicer way to **consume** promises — async code that **looks like** synchronous code.

```js
const getPosition = function () {
  return new Promise(function (resolve, reject) {
    navigator.geolocation.getCurrentPosition(resolve, reject);
  });
};

const whereAmI = async function () {                // 1. mark the function async
  // Geolocation
  const pos = await getPosition();                  // 2. await a promise → get its fulfilled value
  const { latitude: lat, longitude: lng } = pos.coords;

  // Reverse geocoding
  const resGeo = await fetch(`https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lng}`);
  const dataGeo = await resGeo.json();

  // Country data
  const res = await fetch(`http://localhost:5000/countries/v5/codes.alpha_2/${dataGeo.countryCode}`);
  const data = await res.json();
  renderCountry(data.data.objects[0]);
};

whereAmI();
console.log('FIRST');     // ← logged FIRST, before anything inside whereAmI finishes
```

- **`async function`** — keeps running **in the background** while the code that called it continues. It **always returns a promise**.
- **`await promise`** — **pauses the execution of the async function** until the promise is settled, and gives back the **fulfilled value**. No `.then` needed.
- This **does not block** the main thread: only the async function is paused, and it's running in the background. That's why `'FIRST'` prints first.
- **`await` only works inside an `async` function** (next section: also at the top level of modules).
- Async/await is **syntactic sugar over `.then`** — promises are still there behind the scenes:

```js
const res = await fetch(url);
console.log(res);
// is the same as
fetch(url).then(res => console.log(res));
```

> **My version** takes a country name instead of using geolocation:
>
> ```js
> async function whereAmI(country) {
>   try {
>     const response = await fetch(`http://localhost:5000/countries/v5/names.common/${country}`);
>     if (!response.ok) {
>       throw new Error(`Country: "${country}" not found (${response.status})`);
>     }
>     const data = await response.json();
>     const [countryData] = data?.data?.objects;
>     if (!countryData) {
>       throw new Error(`Country: "${country}" Error: (${response.status})`);
>     }
>     renderCountry(countryData);
>     console.log(`2: whereAmI(${country}) function done `);
>     return country;
>   } catch (err) {
>     console.log(err);
>     renderError(`${err.message}.`);
>   }
> }
> console.log(`1: try to render country data.`);   // prints before any "2: ..."
> ```

⚠️ **Bug in my version:** `const [countryData] = data?.data?.objects;` — optional chaining doesn't protect the **destructuring**. If `data.data` is missing, the right side is `undefined`, and `const [x] = undefined` throws *"undefined is not iterable"*. Give it a fallback: `data?.data?.objects ?? []`. (Our API always sends `data.objects` when `ok` is true, so it doesn't happen today — it would with another API.)

---

## 18. Error Handling With try...catch

With async/await we can't chain `.catch`. We use **`try...catch`**, which works with any code (it's much older than promises):

```js
try {
  let y = 1;
  const x = 2;
  x = 3;                    // TypeError: Assignment to constant variable
} catch (err) {
  alert(err.message);       // the error is caught → the script doesn't crash
}
```

In an async function:

```js
const whereAmI = async function () {
  try {
    // Geolocation
    const pos = await getPosition();
    const { latitude: lat, longitude: lng } = pos.coords;

    // Reverse geocoding
    const resGeo = await fetch(`https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lng}`);
    if (!resGeo.ok) throw new Error('Problem getting location data');
    const dataGeo = await resGeo.json();

    // Country data
    const res = await fetch(`http://localhost:5000/countries/v5/codes.alpha_2/${dataGeo.countryCode}`);
    if (!res.ok) throw new Error('Problem getting country');
    const data = await res.json();
    renderCountry(data.data.objects[0]);
  } catch (err) {
    console.error(`${err} 💥`);
    renderError(`💥 ${err.message}`);
  }
};
```

- `catch` receives: errors from **rejected awaited promises** (e.g. user denied geolocation, no internet) **and** errors we **throw** ourselves.
- `fetch` still doesn't reject on 404/403 → **check `.ok` after every `fetch` and throw**, like in §10.

> **Bug in the video:** the country check was written `if (!resGeo.ok)` — it tests the **geocoding** response again. It must be `if (!res.ok)`. The final code fixes it in this lecture, but the copy in the next lecture ("Returning Values") still has the bug.

---

## 19. Returning Values from Async Functions

```js
console.log('1: Will get location');
const city = whereAmI();
console.log(city);                     // Promise {<pending>}  — NOT the string!
console.log('3: Finished getting location');
```

- An async function **always returns a promise**. The value we `return` becomes the **fulfilled value** of that promise. At the moment of the `console.log` JS has no idea what it will be.

```js
const whereAmI = async function () {
  try {
    // ... same as §18 ...
    return `You are in ${dataGeo.city}, ${dataGeo.countryName}`;   // → fulfilled value
  } catch (err) {
    console.error(`${err} 💥`);
    renderError(`💥 ${err.message}`);

    // Reject the promise returned from the async function
    throw err;                                                    // ← re-throw!
  }
};
```

⚠️ **An error caught inside the async function does NOT reject its promise.** The `catch` handles it, then the function ends normally → the promise is **fulfilled with `undefined`**. To let the caller know it failed, **re-throw** the error in the `catch` block.

**Consuming it — way 1: mix with `.then` (works, but mixes two styles):**

```js
console.log('1: Will get location');
whereAmI()
  .then(city => console.log(`2: ${city}`))
  .catch(err => console.error(`2: ${err.message} 💥`))
  .finally(() => console.log('3: Finished getting location'));
```

**Way 2 ✅: an async IIFE** (we can't use `await` outside an async function):

```js
console.log('1: Will get location');
(async function () {
  try {
    const city = await whereAmI();
    console.log(`2: ${city}`);
  } catch (err) {
    console.error(`2: ${err.message} 💥`);
  }
  console.log('3: Finished getting location');   // after try/catch = like .finally
})();
```

Output: `1: …` → `2: You are in …` → `3: Finished …` (or `1` → `2: …💥` → `3` on error).

⚠️ **Bug in my version:** my `whereAmI` has a `catch` but **no `throw err`**. So a wrong country (`'aa'`) doesn't reject — the promise is fulfilled with `undefined`. Every combinator in §20–21 is fooled by this: they think the call **succeeded**. Add `throw err;` at the end of the `catch`.

---

## 20. Running Promises in Parallel

Get the capitals of 3 countries. **In sequence** (bad when the calls don't depend on each other):

```js
const data1 = await getJSON(`http://localhost:5000/countries/v5/names.common/${c1}`);
const data2 = await getJSON(`http://localhost:5000/countries/v5/names.common/${c2}`);   // waits for c1 first…
const data3 = await getJSON(`http://localhost:5000/countries/v5/names.common/${c3}`);   // …waits for c2
console.log([data1, data2, data3].map(d => d.data.objects[0].capitals[0].name));
```

In DevTools → Network you see a **waterfall**: each request starts only after the previous one finished. Pointless waiting — the 2nd call doesn't need the result of the 1st.

**In parallel with `Promise.all`:**

```js
const get3Countries = async function (c1, c2, c3) {
  try {
    const data = await Promise.all([
      getJSON(`http://localhost:5000/countries/v5/names.common/${c1}`),
      getJSON(`http://localhost:5000/countries/v5/names.common/${c2}`),
      getJSON(`http://localhost:5000/countries/v5/names.common/${c3}`),
    ]);
    console.log(data.map(d => d.data.objects[0].capitals[0].name));   // ['Lisbon', 'Ottawa', 'Dodoma']
  } catch (err) {
    console.error(err);
  }
};
get3Countries('portugal', 'canada', 'tanzania');
```

- **`Promise.all(array)`** — takes an **array** (an iterable) of promises and returns **one new promise** that runs them all **at the same time**.
- Its fulfilled value is an **array of all the results**, in the **same order as the input** (not the order they arrived).
- ⚠️ **Short-circuits:** if **one** promise rejects, the whole `Promise.all` **rejects** right away.
- It's called a **combinator** — it combines several promises into one.

> **Good practice:** whenever async operations don't depend on each other, run them **in parallel** with `Promise.all`.

⚠️ **Bug in my version** (commented out):

```js
await Promise.all(
  whereAmI('portugal'),
  whereAmI('morocco'),     // ← separate arguments, NOT an array
  whereAmI('germany'),
);
```

`Promise.all` takes **one** iterable. It gets a single promise, which isn't iterable, so it **rejects with a `TypeError`** (*…is not iterable*). And since the IIFE has no `try/catch`, it's an *"Uncaught (in promise)"* and `'3: whereAmI is called.'` never prints. The countries still appear, because the `whereAmI(...)` calls ran **before** `Promise.all` was even called — so it looks like it works. Fix: wrap them in `[ ]`.

---

## 21. Other Promise Combinators: race, allSettled and any

| Combinator | Settles when… | Fulfilled value | Rejects when… |
|---|---|---|---|
| **`Promise.all`** | all fulfilled, or the first rejects | array of all values (input order) | **any one** rejects (short-circuit) |
| **`Promise.race`** | the **first** one settles (fulfilled **or** rejected) | the winner's value | the winner rejected |
| **`Promise.allSettled`** (ES2020) | **all** have settled — never short-circuits | array of `{ status, value }` / `{ status, reason }` | never |
| **`Promise.any`** (ES2021) | the **first fulfilled** one — rejections are ignored | the first fulfilled value | **all** reject → `AggregateError` |

### `Promise.race`

```js
(async function () {
  const res = await Promise.race([
    getJSON(`http://localhost:5000/countries/v5/names.common/italy`),
    getJSON(`http://localhost:5000/countries/v5/names.common/egypt`),
    getJSON(`http://localhost:5000/countries/v5/names.common/mexico`),
  ]);
  console.log(res.data.objects[0]);   // whichever country answered first
})();
```

Useful against requests that **never end** or take **too long** — race them against a timer that **rejects**:

```js
const timeout = function (sec) {
  return new Promise(function (_, reject) {      // _ = we don't need resolve
    setTimeout(function () {
      reject(new Error('Request took too long!'));
    }, sec * 1000);
  });
};

Promise.race([getJSON(`http://localhost:5000/countries/v5/names.common/tanzania`), timeout(5)])
  .then(res => console.log(res.data.objects[0]))
  .catch(err => console.error(err));   // if the fetch takes > 5 s → 'Request took too long!'
```

### `Promise.allSettled`

```js
Promise.allSettled([
  Promise.resolve('Success'),
  Promise.reject('ERROR'),
  Promise.resolve('Another success'),
]).then(res => console.log(res));
// [ { status: 'fulfilled', value: 'Success' },
//   { status: 'rejected',  reason: 'ERROR' },
//   { status: 'fulfilled', value: 'Another success' } ]

Promise.all([
  Promise.resolve('Success'),
  Promise.reject('ERROR'),
  Promise.resolve('Another success'),
])
  .then(res => console.log(res))
  .catch(err => console.error(err));   // 'ERROR' — all short-circuits
```

### `Promise.any`

```js
Promise.any([
  Promise.resolve('Success'),
  Promise.reject('ERROR'),
  Promise.resolve('Another success'),
])
  .then(res => console.log(res))       // 'Success' — the rejected one is ignored
  .catch(err => console.error(err));   // only if ALL reject
```

> **My version** tries `race`, `allSettled` and `any` with my `whereAmI(...)` calls, including a wrong country `'aa'`. Because my `whereAmI` never re-throws (§19), `'aa'` **fulfills with `undefined`**:
> - `allSettled` shows **all 5 as `'fulfilled'`** — one with `value: undefined`.
> - `race` never rejects, and `any` can resolve with **`undefined`** if the 404 for `'aa'` comes back first.
>
> With `throw err;` in the `catch`, they behave like the table above.

---

## 22. Challenge #3 — loadNPause and loadAll

**PART 1:** rewrite the consuming part of Challenge #2 with async/await → `loadNPause`. Compare both versions.

**PART 2:**
1. Async function `loadAll(imgArr)`.
2. `.map` over the array and load every image with `createImage` → `imgs`.
3. Look at `imgs` in the console — is it what you expected?
4. Use a promise combinator to get the actual images.
5. Add the `parallel` class to all images (it has CSS styles).

Test data: `['img/img-1.jpg', 'img/img-2.jpg', 'img/img-3.jpg']` (turn off `loadNPause` first).

```js
// PART 1
const loadNPause = async function () {
  try {
    // Load image 1
    let img = await createImage('img/img-1.jpg');
    console.log('Image 1 loaded');
    await wait(2);
    img.style.display = 'none';

    // Load image 2
    img = await createImage('img/img-2.jpg');
    console.log('Image 2 loaded');
    await wait(2);
    img.style.display = 'none';
  } catch (err) {
    console.error(err);
  }
};
// loadNPause();

// PART 2
const loadAll = async function (imgArr) {
  try {
    const imgs = imgArr.map(async img => await createImage(img));
    console.log(imgs);                          // [Promise, Promise, Promise] — NOT images!
    const imgsEl = await Promise.all(imgs);
    console.log(imgsEl);                        // [img, img, img]
    imgsEl.forEach(img => img.classList.add('parallel'));
  } catch (err) {
    console.error(err);
  }
};
loadAll(['img/img-1.jpg', 'img/img-2.jpg', 'img/img-3.jpg']);
```

- **Part 1:** no global `currentImg` — a normal `let img` variable is enough, because all the code is in one function scope. Much easier to read than the `.then` chain.
- **Part 2:** an **async callback always returns a promise** → `.map` gives an **array of promises**. `Promise.all` turns it into an array of images. The 3 images load **in parallel**.
- `async img => await createImage(img)` does the same as `img => createImage(img)` — the wrapper adds nothing.

> The task text says the class is `'paralell'` (typo). The CSS class is **`parallel`**: `.images img.parallel`.

> Not in my `script.js` yet (my `index.html` already has the `.images` div and my `img/` folder has the 3 images).

---

## 23. Our Own Country API

### Why

The API URL used in the course (`restcountries.com/v2`) is **outdated**, and the new restcountries **v5** API needs a **subscription**. So we created **our own country API**: a small **ASP.NET** app (C#) in `country/`. It answers like restcountries v5, from its own data of 250 countries, and needs no key.

Run it: `cd country && dotnet run` → **`http://localhost:5000`**. Test requests are in `country/country.http`.

### Endpoints

| Request | Gives |
|---|---|
| `GET /countries/v5/names.common/portugal` | a country by its common name |
| `GET /countries/v5/codes.alpha_3/PRT` | by 3-letter code — the codes in `borders` |
| `GET /countries/v5/codes.alpha_2/PT` | by 2-letter code — BigDataCloud's `countryCode` |
| `GET /countries/v5?limit=5&offset=0` | a page of all the countries |

- The value must match **exactly**, but it's **not case-sensitive** (`portugal` = `Portugal`). A space can be `%20` or `+` (`united+states`); `fetch` turns a normal space into `%20` by itself.
- Other properties work the same way: `names.official`, `region`, `subregion`, `capitals`, `borders`, `currencies`, `languages`, `calling_codes`, `landlocked`.

### Response shape

```js
// 200 OK — GET /countries/v5/names.common/portugal
{
  data: {
    objects: [                          // ALWAYS an array, even for one country
      {
        names: { common: 'Portugal', official: 'Portuguese Republic', ... },
        codes: { alpha_2: 'PT', alpha_3: 'PRT', ccn3: '620', cioc: 'POR' },
        capitals: [{ name: 'Lisbon' }],
        flag: { emoji: '🇵🇹', url_png: '…/pt.png', url_svg: '…/pt.svg' },
        region: 'Europe',
        subregion: 'Southern Europe',
        population: 10804871,
        languages: [{ iso639_3: 'por', name: 'Portuguese' }],
        currencies: [{ code: 'EUR', name: 'Euro', symbol: '€' }],
        borders: ['ESP'],               // [] for islands
        ...
      },
    ],
    meta: { total: 1, count: 1, limit: 25, offset: 0, more: false },
  },
}

// 404 Not Found — unknown country (or unknown property)
{ errors: [{ message: "No country found with names.common = 'wrongCountry'." }] }
```

So in the code: `const [country] = data.data.objects;` then `country.names.common`, `country.flag.url_svg`, `country.currencies[0].name`…

- A 404 makes `response.ok` `false` → we throw our own error (§10).
- **CORS is enabled** (`AllowAnyOrigin`). The page is served from another **origin** (a different port is a different origin, e.g. Live Server on `:5500`). Without the CORS headers from the server, the browser **blocks** our code from reading the response.

⚠️ **Bug in my `getCountryHtml`:** `${response.currencies.code}` — `currencies` is an **array**, so this shows **"CUR: undefined"**. Use `response.currencies[0]?.code`.

> **Warning!** My old v5 API key is still inside commented-out code in `script.js` and in `api.txt` — remove it before committing that folder.

---

## 24. Clean Asynchronous Code

From the "modern and clean code" review slide:

- **Consume promises with async/await** for the best readability.
- **Whenever possible, run promises in parallel** (`Promise.all`).
- **Handle errors and promise rejections** — check `response.ok`, `throw`, and have a `.catch` / `try...catch` (and re-throw from async functions that others consume).
- **Avoid callback-based asynchronous APIs** — promisify them (§15).

---

## 25. Cheat Sheet

```js
// SYNC vs ASYNC
// sync = line by line, blocks · async = runs after a "background" task finishes, non-blocking
// callbacks / addEventListener alone do NOT make code async

// XMLHttpRequest (old)
const request = new XMLHttpRequest();
request.open('GET', url);
request.send();
request.addEventListener('load', function () { const data = JSON.parse(this.responseText); });

// FETCH + PROMISES
fetch(url, { headers: { Authorization: 'Bearer <key>' } })   // → Promise (pending)
  .then(res => {
    if (!res.ok) throw new Error(`Not found (${res.status})`); // fetch rejects ONLY on network errors
    return res.json();                                         // json() is async too → return it
  })
  .then(data => {
    render(data);
    return fetch(url2);            // RETURN the next promise → flat chain (never nest .then)
  })
  .then(res => res.json())
  .catch(err => console.error(err.message))   // catches errors from ANYWHERE above
  .finally(() => hideSpinner());              // always runs

// PROMISE LIFECYCLE
// pending → settled: fulfilled (value) | rejected (error) — settles ONCE

// BUILD / PROMISIFY
const wait = sec => new Promise(resolve => setTimeout(resolve, sec * 1000));
const getPosition = () => new Promise((resolve, reject) =>
  navigator.geolocation.getCurrentPosition(resolve, reject));
new Promise((resolve, reject) => { /* executor runs NOW */ reject(new Error('…')); });
Promise.resolve(x); Promise.reject(new Error('…'));   // already settled

// EVENT LOOP
// call stack empty → run ALL microtasks (promise callbacks) → then ONE callback-queue task (timers, events)
// order: sync code → microtasks → timers.  Timer delay = minimum, not a guarantee.

// ASYNC / AWAIT (ES2017)
const f = async function () {
  try {
    const res = await fetch(url);           // pauses ONLY this function
    if (!res.ok) throw new Error('…');
    const data = await res.json();
    return data;                            // → fulfilled value of f()'s promise
  } catch (err) {
    console.error(err);
    throw err;                              // re-throw, or f() FULFILLS with undefined
  }
};
f();                                        // Promise {<pending>} — always a promise
(async () => {                              // async IIFE to await outside a function
  try { const d = await f(); } catch (err) { … }
})();

// COMBINATORS — all take ONE array
await Promise.all([p1, p2, p3]);      // parallel · array in input order · rejects if ANY rejects
await Promise.race([p, timeout(5)]);  // first SETTLED (fulfilled or rejected)
await Promise.allSettled([p1, p2]);   // never short-circuits · [{status, value|reason}]
await Promise.any([p1, p2]);          // first FULFILLED · AggregateError if all reject
const imgs = arr.map(async x => …);   // → array of PROMISES → await Promise.all(imgs)
```

**Summary:** async code runs its slow part in the browser's Web APIs and its callback later through the event loop (promise callbacks first). Promises replace nested callbacks with flat chains. `async`/`await` is the readable way to consume them. Always check `response.ok`, handle errors (and re-throw them from async functions), and run independent promises in parallel with `Promise.all`.
