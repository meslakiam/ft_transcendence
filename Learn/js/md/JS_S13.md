# JS Section 13 — Advanced DOM and Events (Bankist Website) (Quick Revision)

> Sources: my `Section-13-Advanced-DOM-and-Events-PROJECT/script.js`, instructor's `13-Advanced-DOM-Bankist/final/script.js`, `theory-lectures-v2.3.pdf`.

**The project:** the *Bankist* marketing page — modal window, smooth scrolling, page navigation, tabbed component, menu fade, sticky nav, sections revealed on scroll, lazy-loaded images and a slider. Everything is built with **vanilla DOM + events**, no framework.

---

## Table of Contents

1. [How the DOM Really Works](#1-how-the-dom-really-works)
2. [Selecting, Creating & Deleting Elements](#2-selecting-creating--deleting-elements)
3. [Styles, Attributes & Classes](#3-styles-attributes--classes)
4. [Smooth Scrolling](#4-smooth-scrolling)
5. [Types of Events & Event Handlers](#5-types-of-events--event-handlers)
6. [Event Propagation: Bubbling & Capturing](#6-event-propagation-bubbling--capturing)
7. [Event Propagation in Practice](#7-event-propagation-in-practice)
8. [Event Delegation: Page Navigation](#8-event-delegation-page-navigation)
9. [DOM Traversing](#9-dom-traversing)
10. [Building a Tabbed Component](#10-building-a-tabbed-component)
11. [Passing Arguments to Event Handlers](#11-passing-arguments-to-event-handlers)
12. [Sticky Navigation: The Scroll Event](#12-sticky-navigation-the-scroll-event)
13. [The Intersection Observer API](#13-the-intersection-observer-api)
14. [Revealing Elements on Scroll](#14-revealing-elements-on-scroll)
15. [Lazy Loading Images](#15-lazy-loading-images)
16. [Building a Slider Component](#16-building-a-slider-component)
17. [Lifecycle DOM Events](#17-lifecycle-dom-events)
18. [Efficient Script Loading: defer & async](#18-efficient-script-loading-defer--async)
19. [Cheat Sheet](#19-cheat-sheet)

---

## 1. How the DOM Really Works

The **DOM** is the interface between JavaScript and the browser: create / modify / delete HTML elements, set styles, classes and attributes, and listen to events. The DOM **tree** is generated from the HTML document.

The DOM is a huge **API**, organized behind the scenes as a chain of **node types that inherit from each other**:

```
                    EventTarget                 ← .addEventListener()  .removeEventListener()
                   /           \
                 Node          Window           ← global object (lots of non-DOM stuff too)
              /   |   \   \
       Element  Text  Comment  Document         ← Document: .querySelector() .createElement() .getElementById()
          |
     HTMLElement
          |
  HTMLButtonElement, HTMLDivElement, ...        ← one type per HTML element
```

- **`EventTarget`** — the root. Both `Node` and `Window` inherit from it, which is why `addEventListener` works on *everything* (elements, `document`, `window`).
- **`Node`** — anything in the tree: `.textContent`, `.childNodes`, `.parentNode`, `.cloneNode()`.
- **`Element`** → **`HTMLElement`** → one specific class per tag. `.innerHTML`, `.classList`, `.children`, `.append()`, `.remove()`, `.querySelector()`, `.closest()`, `.matches()`, `.scrollIntoView()`, `.setAttribute()`.

⚠️ This is **inheritance of methods and properties**, *not* the DOM tree. It's why any `<button>` has `.addEventListener()` (from EventTarget), `.cloneNode()` (Node) and `.closest()` (Element).

> The DOM is **not** part of JavaScript. It's a **Web API** provided by the browser — JS just gets access to it.

---

## 2. Selecting, Creating & Deleting Elements

**Selecting — special elements (no selector needed):**
```js
document.documentElement;  // the whole <html>
document.head;
document.body;
```

**Selecting — with selectors:**
```js
document.querySelector('.header');        // first match (or null)
document.querySelectorAll('.section');    // NodeList — STATIC snapshot, does not update

document.getElementById('section--1');    // no # here
document.getElementsByTagName('button');  // HTMLCollection — LIVE, updates with the DOM
document.getElementsByClassName('btn');   // HTMLCollection — LIVE
```

⚠️ `querySelectorAll` → a **static** `NodeList`. `getElementsBy*` → a **live** `HTMLCollection`: delete an element from the DOM and it vanishes from the collection immediately. Neither is a real array — spread it (`[...]`) or use `Array.from()` for array methods (a NodeList does have `forEach`, an HTMLCollection does not).

**Creating & inserting:**
```js
const message = document.createElement('div');   // in memory only, NOT in the DOM yet
message.classList.add('cookie-message');
message.textContent = 'We use cookies for improved functionality and analytics.';
message.innerHTML =
  'We use cookies for improved functionality and analytics. <button class="btn btn--close-cookie">Got it!</button>';

header.prepend(message);   // as the FIRST child
header.append(message);    // as the LAST child
header.before(message);    // as a SIBLING, before header
header.after(message);     // as a SIBLING, after header
```

⚠️ An element is **unique** — `prepend` then `append` *moves* it, it does not duplicate. To insert it twice, clone:
```js
header.append(message.cloneNode(true)); // true = deep clone (children included)
```

**`insertAdjacentHTML(position, html)`** — the fastest way to inject markup (used all over Bankist):
```js
//  beforebegin  <div>  afterbegin ... beforeend  </div>  afterend
document.querySelector('.nav__links').insertAdjacentHTML(
  'beforeend',
  `<li class="nav__item"><a class="nav__link" href="#section--1">insert HTML Test</a></li>`
);
```

**Deleting:**
```js
message.remove();                          // ✅ modern
message.parentElement.removeChild(message); // old way ("DOM traversing" upwards)
```

---

## 3. Styles, Attributes & Classes

**Styles** — set as **inline** styles, so they always win over the stylesheet:
```js
message.style.backgroundColor = '#37383d';  // camelCase, value is a STRING with the unit
message.style.width = '120%';

message.style.color;            // '' → only reads INLINE styles we set ourselves
getComputedStyle(message).color;   // 'rgb(187, 187, 187)' → the real, resolved value
getComputedStyle(message).height;  // '43px'

// computed values come back as strings with units → parse before doing math
message.style.height = Number.parseFloat(getComputedStyle(message).height) + 30 + 'px';
```

**CSS custom properties** (variables) live on `:root` = `document.documentElement`:
```js
document.documentElement.style.setProperty('--color-primary', 'orangered');
// works for normal properties too: el.style.setProperty('height', '10px')
```

**Attributes — property vs attribute:**
```js
const logo = document.querySelector('.nav__logo');

// STANDARD attributes → available as properties
logo.alt;        // 'Bankist logo'
logo.className;  // 'nav__logo'   ⚠️ not .class
logo.alt = 'Beautiful minimalist logo';

// NON-standard attributes → property is undefined, must use getAttribute
logo.designer;                  // undefined
logo.getAttribute('designer');  // 'Jonas'
logo.setAttribute('company', 'Bankist');

// absolute vs relative
logo.src;                  // 'http://127.0.0.1:8080/img/logo.png'  ← resolved
logo.getAttribute('src');  // 'img/logo.png'                        ← as written in HTML

const link = document.querySelector('.nav__link--btn');
link.href;                  // 'http://127.0.0.1:8080/#'
link.getAttribute('href');  // '#'
```

**Data attributes** — any `data-*` attribute, read from `dataset` in **camelCase**:
```html
<img class="nav__logo" data-version-number="3.0" />
```
```js
logo.dataset.versionNumber; // '3.0'   (always a string)
```
These are the standard way to store custom data in the DOM — used for the tabs (`data-tab`) and the slider dots (`data-slide`).

**Classes:**
```js
logo.classList.add('c', 'j');      // several at once
logo.classList.remove('c', 'j');
logo.classList.toggle('c');
logo.classList.contains('c');      // ⚠️ contains, not includes
logo.classList.replace('a', 'b');

// ❌ don't: overwrites ALL existing classes
logo.className = 'jonas';
```

---

## 4. Smooth Scrolling

`getBoundingClientRect()` returns the element's box **relative to the viewport** (so it changes as you scroll).

```js
const btnScrollTo = document.querySelector('.btn--scroll-to');
const section1 = document.querySelector('#section--1');

btnScrollTo.addEventListener('click', function (e) {
  const s1coords = section1.getBoundingClientRect();
  // { x, y, top, left, right, bottom, width, height }

  window.scrollY;  // current vertical scroll (pageYOffset is the deprecated alias)
  window.scrollX;
  document.documentElement.clientHeight;  // viewport height (without scrollbars)
  document.documentElement.clientWidth;

  // OLD WAY — viewport position + current scroll = absolute position in the page
  window.scrollTo(s1coords.left + window.scrollX, s1coords.top + window.scrollY);

  // with smooth behavior → needs the object form
  window.scrollTo({
    left: s1coords.left + window.scrollX,
    top: s1coords.top + window.scrollY,
    behavior: 'smooth',
  });

  // ✅ MODERN WAY — one line, no math
  section1.scrollIntoView({ behavior: 'smooth' });
});
```

---

## 5. Types of Events & Event Handlers

An **event** is a signal that something happened (click, mouse move, key press, scroll…). The handler fires whether or not we listen for it — we just choose to react.

Three ways to attach a handler:

```js
const h1 = document.querySelector('h1');
const alertH1 = e => console.log('You are reading the heading!');

// 1. ✅ addEventListener
h1.addEventListener('mouseenter', alertH1);
h1.removeEventListener('mouseenter', alertH1);   // needs a NAMED function
setTimeout(() => h1.removeEventListener('mouseenter', alertH1), 3000); // listen only for a while

// 2. on-property (old)
h1.onmouseenter = function (e) { ... };   // only ONE handler; a second assignment overwrites it

// 3. ❌ HTML attribute — never do this
// <h1 onclick="alert('HTML alert')">
```

**Why `addEventListener` wins:** multiple handlers on the same event, and it can be removed.

`mouseenter` vs `mouseover`: `mouseenter` does **not** bubble and does not re-fire for children; `mouseover`/`mouseout` **do** bubble (that's exactly why the menu-fade in §11 uses them).

---

## 6. Event Propagation: Bubbling & Capturing

An event fired on an element does not start there — it starts at the `document` root:

```
1. CAPTURING PHASE   document → html → body → ... → parent      (travelling DOWN)
2. TARGET PHASE      the element where the event happened
3. BUBBLING PHASE    parent → ... → body → html → document      (travelling UP)
```

Key consequences:

- During bubbling the event passes through **every parent**, so a handler on a parent also fires — **as if it happened on the parent itself**. This is what makes **event delegation** possible.
- By default, handlers listen in the **target + bubbling** phase, *not* the capturing phase.
- `addEventListener(type, fn, true)` → listen during the **capturing** phase instead.
- Not all events bubble (e.g. `mouseenter`, `focus`, `blur`, `load`).

```js
e.target;         // where the event ORIGINATED
e.currentTarget;  // where the handler is ATTACHED (=== this in a regular function handler)
e.stopPropagation();  // stop the event from travelling further up — use sparingly
```

---

## 7. Event Propagation in Practice

Three nested elements, all listening for `click` — clicking the innermost link fires all three:

```js
const randomInt = (min, max) => Math.floor(Math.random() * (max - min + 1) + min);
const randomColor = () => `rgb(${randomInt(0, 255)},${randomInt(0, 255)},${randomInt(0, 255)})`;

document.querySelector('.nav__link').addEventListener('click', function (e) {
  this.style.backgroundColor = randomColor();
  console.log('LINK', e.target, e.currentTarget);
  console.log(e.currentTarget === this);  // true
  // e.stopPropagation();   // ← the other two would never change color
});

document.querySelector('.nav__links').addEventListener('click', function (e) {
  this.style.backgroundColor = randomColor();
  console.log('CONTAINER', e.target, e.currentTarget);
});

document.querySelector('.nav').addEventListener('click', function (e) {
  this.style.backgroundColor = randomColor();
  console.log('NAV', e.target, e.currentTarget);
}, true);   // ← capturing: NAV logs FIRST, before LINK
```

In all three handlers `e.target` is the **same** (the clicked link), while `e.currentTarget` / `this` differ. Click the container instead and only two handlers run — the event never reaches the link, because it travels through **ancestors**, not siblings or children.

---

## 8. Event Delegation: Page Navigation

Attaching a listener to every `.nav__link` works, but creates one listener per element — bad if there are hundreds, and it misses elements added later.

```js
// ❌ one listener per link
document.querySelectorAll('.nav__link').forEach(function (el) {
  el.addEventListener('click', function (e) {
    e.preventDefault();
    const id = this.getAttribute('href');       // '#section--1' — relative, not the full URL
    document.querySelector(id).scrollIntoView({ behavior: 'smooth' });
  });
});
```

**Event delegation** — 2 steps:
1. Attach **one** listener to a common **parent**.
2. Determine what element originated the event (`e.target`) — the **matching strategy**.

```js
// ✅ my version — guard clause style
document.querySelector('.nav__links').addEventListener('click', function (e) {
  if (!e.target.classList.contains('nav__link')) return;   // ignore clicks on the <ul> / gaps

  e.preventDefault();
  const id = e.target.getAttribute('href');
  document.querySelector(id).scrollIntoView({ behavior: 'smooth' });
});
```

The matching strategy is essential — without it, a click on the container itself would crash on `querySelector(null)`.

> Delegation is also the **only** way to handle events on elements that don't exist yet when the script runs (see the slider dots in §16).

---

## 9. DOM Traversing

Walking the tree relative to an element — needed when the structure isn't known up front.

```js
const h1 = document.querySelector('h1');

// ⬇️ DOWNWARDS: children
h1.querySelectorAll('.highlight');  // ALL descendants, no matter how deep
h1.childNodes;      // NodeList: text nodes, comments, elements — everything, DIRECT children only
h1.children;        // HTMLCollection: ✅ element children only, LIVE, DIRECT children only
h1.firstElementChild.style.color = 'white';
h1.lastElementChild.style.color = 'orangered';

// ⬆️ UPWARDS: parents
h1.parentNode;      // direct parent (any node)
h1.parentElement;   // direct parent (element)

// ✅ closest() — nearest ANCESTOR matching a selector (the opposite of querySelector)
h1.closest('.header').style.background = 'var(--gradient-secondary)';
h1.closest('h1').style.background = 'var(--gradient-primary)';  // matches the element itself

// ↔️ SIDEWAYS: siblings — JS only gives DIRECT siblings
h1.previousElementSibling;   // often null
h1.nextElementSibling;
h1.previousSibling;          // any node (usually a text node)
h1.nextSibling;

// trick: for ALL siblings, go up to the parent and read its children
[...h1.parentElement.children].forEach(function (el) {
  if (el !== h1) el.style.transform = 'scale(0.5)';
});
```

⚠️ `closest()` **includes the element itself** if it matches. It's the perfect partner to event delegation, when the click can land on a child of the real target.

---

## 10. Building a Tabbed Component

One listener on the tab container. `e.target` may be the `<span>` *inside* the button → `closest('.operations__tab')` climbs back up to the button.

```js
const tabs = document.querySelectorAll('.operations__tab');
const tabsContainer = document.querySelector('.operations__tab-container');
const tabsContent = document.querySelectorAll('.operations__content');

tabsContainer.addEventListener('click', function (e) {
  const clicked = e.target.closest('.operations__tab');

  if (!clicked) return;   // ✅ guard clause — click landed on the container itself

  // clear, then set
  tabs.forEach(t => t.classList.remove('operations__tab--active'));
  tabsContent.forEach(c => c.classList.remove('operations__content--active'));

  clicked.classList.add('operations__tab--active');
  document
    .querySelector(`.operations__content--${clicked.dataset.tab}`)   // data-tab="1" → .operations__content--1
    .classList.add('operations__content--active');
});
```

**My version** — instead of clearing *all* tabs every time, it removes the class from the one currently active and bails out early if the clicked tab is already active:

```js
const parentTabBtns = document.querySelector('.operations__tab-container');
const parent = parentTabBtns.parentElement;

function activeTab(el) {
  const btnTab = el.target.closest('.operations__tab');

  if (!btnTab?.classList.contains('operations__tab') ||
      btnTab.classList.contains('operations__tab--active')) return;

  parentTabBtns.querySelector('.operations__tab--active')?.classList.remove('operations__tab--active');
  parent.querySelector('.operations__content--active')?.classList.remove('operations__content--active');

  const contentTab = parent.querySelector(`.operations__content--${btnTab.dataset.tab}`);

  btnTab.classList.add('operations__tab--active');
  contentTab.classList.add('operations__content--active');
}

parentTabBtns.addEventListener('click', activeTab);
```
Optional chaining (`?.`) does the guarding here: `btnTab?.` covers "no tab found", and `querySelector(...)?.classList` covers "nothing active yet" on the first click.

---

## 11. Passing Arguments to Event Handlers

A handler function can only receive **one** argument: the event. To pass more, use **`bind`** — it returns a new function with `this` preset, and `this` becomes the smuggled-in argument.

```js
const handleHover = function (e) {
  if (e.target.classList.contains('nav__link')) {
    const link = e.target;
    const siblings = link.closest('.nav').querySelectorAll('.nav__link');
    const logo = link.closest('.nav').querySelector('img');

    siblings.forEach(el => {
      if (el !== link) el.style.opacity = this;   // ← this = the bound value
    });
    logo.style.opacity = this;
  }
};

nav.addEventListener('mouseover', handleHover.bind(0.5));  // fade others out
nav.addEventListener('mouseout', handleHover.bind(1));     // restore
```

`mouseover` / `mouseout` are used (not `mouseenter` / `mouseleave`) because they **bubble** — the event has to reach `.nav` from the individual links.

To pass **several** values, bind an object or an array: `handleHover.bind({ opacity: 0.5, scale: 1.1 })`.

⚠️ **Bug in my version:** my handler takes the opacity as a normal parameter —
```js
function hoverEffect(el, opacity) { ... }
nav.addEventListener('mouseover', hoverEffect.bind(0.5));   // ❌ no fade happens
```
`fn.bind(thisArg)` with a single argument only sets **`this`**; it does not prepend an argument. The handler is still called with just the event, so `el` = the event and `opacity` = `undefined` → `style.opacity = undefined` is an invalid value and is silently ignored. Two ways to fix it:

```js
// A — read it from this (like the instructor), handler keeps one parameter
function hoverEffect(el) { ... el.style.opacity = this; }
nav.addEventListener('mouseover', hoverEffect.bind(0.5));

// B — preset a real argument: bind(thisArg, ...args) → put the event LAST
function hoverEffect(opacity, el) { ... }
nav.addEventListener('mouseover', hoverEffect.bind(null, 0.5));
```

---

## 12. Sticky Navigation: The Scroll Event

The naive approach — listen to `scroll` on `window` and compare positions:

```js
const initialCoords = section1.getBoundingClientRect();

window.addEventListener('scroll', function () {
  if (window.scrollY > initialCoords.top) nav.classList.add('sticky');
  else nav.classList.remove('sticky');
});
```

```css
.nav.sticky {
  position: fixed;
  background-color: rgba(255, 255, 255, 0.95);
}
```

⚠️ **The scroll event is terrible for performance** — it fires continuously, for *every* pixel scrolled, especially on mobile. Use the Intersection Observer instead.

---

## 13. The Intersection Observer API

Lets the browser tell us when a **target element** intersects another element (or the viewport) — asynchronously, with no scroll handler.

```js
const observer = new IntersectionObserver(callback, options);
observer.observe(targetElement);
observer.unobserve(targetElement);   // stop watching (one element)
observer.disconnect();               // stop watching everything
```

**Options:**
| Option | Meaning |
|---|---|
| `root` | the element the target is compared against. `null` = the **viewport** |
| `threshold` | 0…1 (or an array) — the % of the target that must be visible for the callback to fire. `0` = fires when it enters/leaves, `1` = fully visible |
| `rootMargin` | a CSS-like box grown/shrunk around the root, in **px or %** (no other units). Negative shrinks it → the callback fires *earlier* |

The **callback** receives `(entries, observer)`. Each `entry` has `isIntersecting`, `target`, `intersectionRatio`, `rootBounds`, `boundingClientRect`. It fires **both** when the threshold is crossed going in *and* going out.

**Sticky nav — observe the header, not section 1:** the nav becomes sticky exactly when the header has scrolled out.

```js
const header = document.querySelector('.header');
const navHeight = nav.getBoundingClientRect().height;   // ✅ computed, not hardcoded

const stickyNav = function (entries) {
  const [entry] = entries;                              // only one threshold → one entry
  if (!entry.isIntersecting) nav.classList.add('sticky');
  else nav.classList.remove('sticky');
};

const headerObserver = new IntersectionObserver(stickyNav, {
  root: null,
  threshold: 0,
  rootMargin: `-${navHeight}px`,   // stop the box navHeight px early, so the nav appears
});                                 //   just before the header fully leaves

headerObserver.observe(header);
```

> In my version `rootMargin` is hardcoded as `"-90px"`. Reading it from `nav.getBoundingClientRect().height` keeps it correct if the nav's CSS height ever changes.

---

## 14. Revealing Elements on Scroll

Sections start hidden (`opacity: 0; transform: translateY(8rem)`) and fade up as they scroll into view. The CSS does the animation, JS just removes a class.

```css
.section { transition: transform 1s, opacity 1s; }
.section--hidden { opacity: 0; transform: translateY(8rem); }
```

```js
const allSections = document.querySelectorAll('.section');

const revealSection = function (entries, observer) {
  entries.forEach(entry => {
    if (!entry.isIntersecting) return;

    entry.target.classList.remove('section--hidden');   // entry.target → the RIGHT section
    observer.unobserve(entry.target);                   // ✅ done — stop observing it
  });
};

const sectionObserver = new IntersectionObserver(revealSection, { root: null, threshold: 0.15 });

allSections.forEach(function (section) {
  sectionObserver.observe(section);
  section.classList.add('section--hidden');   // ✅ hide from JS, not from the HTML
});
```

Why add `section--hidden` **from JS** rather than in the HTML: if JavaScript fails or is disabled, the page still shows its content instead of staying blank. (I removed the `section--hidden` classes from `index.html` for exactly this reason.)

> **My variant** re-adds `section--hidden` when a section leaves the viewport instead of calling `unobserve`, so sections fade out again on the way back up. It's a deliberate behaviour change — the trade-off is that the observer keeps working for the whole life of the page.

---

## 15. Lazy Loading Images

Images are the heaviest asset on a page. Ship a tiny, blurred placeholder in `src` and the real file in `data-src`; swap them in only when the user is about to reach them.

```html
<img src="img/digital-lazy.jpg" data-src="img/digital.jpg" alt="Computer"
     class="features__img lazy-img" />
```
```css
.lazy-img { filter: blur(20px); }   /* hides the low-res placeholder's artefacts */
```

```js
const imgTargets = document.querySelectorAll('img[data-src]');

const loadImg = function (entries, observer) {
  const [entry] = entries;
  if (!entry.isIntersecting) return;

  entry.target.src = entry.target.dataset.src;   // triggers the download (asynchronous!)

  // ⚠️ remove the blur only once the big image has ACTUALLY loaded,
  //    otherwise slow connections show the placeholder sharp and ugly
  entry.target.addEventListener('load', function () {
    entry.target.classList.remove('lazy-img');
  });

  observer.unobserve(entry.target);
};

const imgObserver = new IntersectionObserver(loadImg, {
  root: null,
  threshold: 0,
  rootMargin: '200px',   // ✅ load 200px EARLY so the swap is invisible to the user
});

imgTargets.forEach(img => imgObserver.observe(img));
```

The whole point is the `load` event: setting `src` only *starts* the download, so the class removal has to wait for it.

---

## 16. Building a Slider Component

All slides are absolutely positioned on top of each other; moving between them is just `translateX`. Slide *i* sits at `100 * (i - current)` %, so the current slide is at `0%`, the next at `100%`, the previous at `-100%`.

Everything is wrapped in a function to keep the variables out of the global scope.

```js
const slider = function () {
  const slides = document.querySelectorAll('.slide');
  const btnLeft = document.querySelector('.slider__btn--left');
  const btnRight = document.querySelector('.slider__btn--right');
  const dotContainer = document.querySelector('.dots');

  let curSlide = 0;
  const maxSlide = slides.length;

  const createDots = function () {
    slides.forEach(function (_, i) {
      dotContainer.insertAdjacentHTML(
        'beforeend',
        `<button class="dots__dot" data-slide="${i}"></button>`
      );
    });
  };

  const activateDot = function (slide) {
    document.querySelectorAll('.dots__dot')
      .forEach(dot => dot.classList.remove('dots__dot--active'));
    document.querySelector(`.dots__dot[data-slide="${slide}"]`)
      .classList.add('dots__dot--active');
  };

  const goToSlide = function (slide) {
    slides.forEach((s, i) => (s.style.transform = `translateX(${100 * (i - slide)}%)`));
  };

  const nextSlide = function () {
    curSlide = curSlide === maxSlide - 1 ? 0 : curSlide + 1;   // wrap around to the start
    goToSlide(curSlide);
    activateDot(curSlide);
  };

  const prevSlide = function () {
    curSlide = curSlide === 0 ? maxSlide - 1 : curSlide - 1;
    goToSlide(curSlide);
    activateDot(curSlide);
  };

  const init = function () {
    goToSlide(0);     // 0%, 100%, 200%, 300%
    createDots();
    activateDot(0);
  };
  init();

  btnRight.addEventListener('click', nextSlide);
  btnLeft.addEventListener('click', prevSlide);

  document.addEventListener('keydown', function (e) {
    if (e.key === 'ArrowLeft') prevSlide();
    e.key === 'ArrowRight' && nextSlide();   // short-circuit instead of if
  });

  // event delegation — the dots don't exist when this runs
  dotContainer.addEventListener('click', function (e) {
    if (e.target.classList.contains('dots__dot')) {
      curSlide = Number(e.target.dataset.slide);   // ⚠️ keep curSlide in sync, or the
      goToSlide(curSlide);                          //   arrows jump from the wrong slide
      activateDot(curSlide);
    }
  });
};
slider();
```

```css
.slider { position: relative; overflow: hidden; }  /* overflow:hidden LAST, after debugging */
.slide  { position: absolute; top: 0; width: 100%; transition: transform 1s; }
```

Tip while building: temporarily `transform: scale(0.4)` the slider and drop `overflow: hidden` so all slides are visible side by side.

> Not implemented in my `script.js` yet — the markup (`.slide`, `.slider__btn--left/right`, `.dots`) and the CSS are already in place in `index.html` / `style.css`.

---

## 17. Lifecycle DOM Events

```js
// fires when the HTML is parsed and the DOM tree is built.
// Does NOT wait for images / external resources.
document.addEventListener('DOMContentLoaded', function (e) {
  console.log('HTML parsed and DOM tree built!', e);
});

// fires when EVERYTHING is loaded: HTML, CSS, images, external resources
window.addEventListener('load', function (e) {
  console.log('Page fully loaded', e);
});

// fires right BEFORE the user leaves the page → ask for confirmation
window.addEventListener('beforeunload', function (e) {
  e.preventDefault();       // required in some browsers
  e.returnValue = '';       // the string is ignored; browsers show their own message
});
```

⚠️ Only use `beforeunload` when there is real unsaved data to lose (a half-filled form, an unsent message) — abusing it is very annoying.

> We don't need to wrap our code in `DOMContentLoaded` when the script uses `defer` or sits at the end of `<body>` — it already runs after the DOM is built.

---

## 18. Efficient Script Loading: defer & async

Where the `<script>` goes, and which attribute it has, changes when the script is fetched and executed.

| | **`<script>` at end of `<body>`** | **`async` in `<head>`** | **`defer` in `<head>`** |
|---|---|---|---|
| Fetching | after HTML is fully parsed | **in parallel** with parsing | **in parallel** with parsing |
| Execution | after HTML is fully parsed | **immediately**, parsing pauses | after HTML is **fully parsed** |
| Order of multiple scripts | in order | ❌ **not guaranteed** (first to arrive runs first) | ✅ in order |
| `DOMContentLoaded` | waits for the script | does **not** wait for async scripts | fires **after** the script executes |

```html
<!-- ✅ best for our own scripts, and whenever order matters (e.g. a library) -->
<script defer src="script.js"></script>

<!-- for 3rd-party scripts where order doesn't matter, e.g. analytics -->
<script async src="https://third-party.com/analytics.js"></script>
```

- **`defer`** — overall the best solution: fetched in parallel, executed at the end, in order.
- **`async`** — only when the script is independent of everything else.
- **End of `<body>`** — the fallback if you must support old browsers (`async`/`defer` are ignored there, so putting them at the body end makes no sense).

A real app usually mixes strategies: `defer` for its own bundle, `async` for third-party tags.

> This is what I did in `index.html`: moved the script from the end of `<body>` into `<head>` with `defer`.

---

## 19. Cheat Sheet

```js
// SELECTING
document.documentElement  document.head  document.body
document.querySelector(sel)        // first, or null
document.querySelectorAll(sel)     // NodeList — STATIC
document.getElementById('id')      // no #
document.getElementsByTagName(tag) // HTMLCollection — LIVE
document.getElementsByClassName(c) // HTMLCollection — LIVE

// CREATING / INSERTING / DELETING
const el = document.createElement('div');
parent.prepend(el)  parent.append(el)  el.before(x)  el.after(x)
el.cloneNode(true)                              // deep copy
el.insertAdjacentHTML(pos, html)                // beforebegin|afterbegin|beforeend|afterend
el.remove()                                     // old: el.parentElement.removeChild(el)

// STYLES / ATTRIBUTES / CLASSES
el.style.backgroundColor = '#333'               // inline only, camelCase, string + unit
getComputedStyle(el).height                     // '43px' → Number.parseFloat(...)
document.documentElement.style.setProperty('--color-primary', 'orangered')
el.alt  el.src  el.className                    // standard attributes (src/href → absolute)
el.getAttribute('x')  el.setAttribute('x', v)   // non-standard, or the raw value
el.dataset.versionNumber                        // <div data-version-number="3.0">
el.classList.add / remove / toggle / contains / replace

// POSITION & SCROLL
el.getBoundingClientRect()                      // relative to the VIEWPORT
window.scrollX  window.scrollY                  // (pageXOffset/pageYOffset = deprecated)
document.documentElement.clientHeight / clientWidth
el.scrollIntoView({ behavior: 'smooth' })       // ✅
window.scrollTo({ left, top, behavior: 'smooth' })

// EVENTS
el.addEventListener(type, fn)                   // ✅ many handlers, removable
el.removeEventListener(type, fn)                // needs a named fn
el.addEventListener(type, fn, true)             // capturing phase
e.target         // where it ORIGINATED
e.currentTarget  // where the handler is attached (=== this in a regular function)
e.preventDefault()   e.stopPropagation()
e.key            // 'Escape' 'ArrowLeft' 'ArrowRight'
// capturing ↓ → target → bubbling ↑     (mouseenter/leave, focus, blur, load don't bubble)

// DELEGATION (1 listener on the parent + matching strategy)
parent.addEventListener('click', e => {
  const clicked = e.target.closest('.child');
  if (!clicked) return;
  ...
});

// PASSING ARGUMENTS TO HANDLERS
fn.bind(value)             // value becomes `this` inside the handler
fn.bind(null, arg)         // arg becomes the FIRST parameter, event comes last

// TRAVERSING
el.querySelectorAll(sel)                        // ⬇️ all descendants
el.children  el.childNodes                      // ⬇️ direct only (children = elements, LIVE)
el.firstElementChild  el.lastElementChild
el.parentElement  el.parentNode                 // ⬆️
el.closest(sel)                                 // ⬆️ nearest ancestor (or itself)
el.previousElementSibling  el.nextElementSibling // ↔️ direct siblings only
[...el.parentElement.children]                  // ↔️ all siblings

// INTERSECTION OBSERVER
const obs = new IntersectionObserver((entries, observer) => {
  entries.forEach(entry => { entry.isIntersecting; entry.target; });
}, { root: null, threshold: 0.15, rootMargin: '200px' });
obs.observe(el);   obs.unobserve(el);   obs.disconnect();
// sticky nav → observe header, rootMargin: `-${navHeight}px`
// reveal     → threshold 0.15, unobserve after revealing
// lazy imgs  → threshold 0, rootMargin '200px', swap src on 'load'

// LIFECYCLE
document.addEventListener('DOMContentLoaded', fn)   // DOM ready (no images)
window.addEventListener('load', fn)                 // everything loaded
window.addEventListener('beforeunload', e => { e.preventDefault(); e.returnValue = ''; })

// SCRIPT LOADING
<script defer src="...">   // ✅ parallel fetch, runs after parsing, in order
<script async src="...">   // parallel fetch, runs immediately, order NOT guaranteed
<script src="...">         // at end of <body>, for old browsers
```
