# Tailwind Section 01 — Introduction (Quick Revision)


**The section:** what **Tailwind CSS** is: a **utility-first** CSS framework. It gives you a huge set of small **utility classes**, each one usually setting **one CSS property** (`p-2` = padding, `font-bold` = font weight), and you combine them in the HTML to build **your own** design, so you barely have to write any CSS. Frameworks like **Bootstrap** give you ready-made **components** instead (alerts, navbars, cards); Tailwind has no `alert` class: you decide what an alert looks like. **Prefixes** make a class conditional: `md:flex-row` only applies from the **medium breakpoint** up (no media queries to write), `hover:text-blue-500` only while the element is **hovered**. The course uses **Tailwind v3**; **v4** is the current version, with the same core concepts. Then the tools that help (**Node.js**, the **Tailwind CSS IntelliSense** extension, **Emmet**, **Live Server**) and the **sandbox**: one HTML page per group of classes, with Tailwind loaded by the **Play CDN** `<script>` tag (fine for learning, **not for production**).

---

## Table of Contents

1. [Tailwind Version (v3 vs v4)](#1-tailwind-version-v3-vs-v4)
2. [What Is Tailwind CSS?](#2-what-is-tailwind-css)
3. [Utility Classes: an Example](#3-utility-classes-an-example)
4. [Tailwind vs Bootstrap](#4-tailwind-vs-bootstrap)
5. [Responsive & State Classes](#5-responsive--state-classes)
6. [Tools](#6-tools)
7. [The Sandbox & the Play CDN](#7-the-sandbox--the-play-cdn)
8. [Cheat Sheet](#8-cheat-sheet)

---

## 1. Tailwind Version (v3 vs v4)

- The course uses **Tailwind CSS v3**: all examples, exercises and projects use v3 syntax and features.
- **Tailwind CSS v4** came out in **January 2025** and is the current version.
- The **core concepts are the same**, and v3 knowledge transfers directly to v4. Most class names are the same too: all the classes in this section exist in v4.
- Where v4 is different, these notes say so in a **v4:** note.
- Docs: `tailwindcss.com` (v4) and `v3.tailwindcss.com` (v3, the course's version).

---

## 2. What Is Tailwind CSS?

**Tailwind** = a CSS framework that uses very **low-level utility classes** to create layouts. It's known as a **utility-first framework**.

**Utility class** = a simple HTML class, typically scoped to a **single, specific CSS property**. (In a framework like Bootstrap, one class can stand for a dozen or more CSS properties.)

- Tailwind gives you a **huge set of utility classes** to create **your own custom components**, so you barely have to write any CSS at all.
- There's **no `alert` class** with a predefined design or anything like that. **You decide** what an alert looks like, with the utilities you're given.

> **Note:** the lecture calls Tailwind "very opinionated" here, but describes the opposite: Tailwind has no opinion about how your components look. The usual word for that is **unopinionated**.

### Why it's fast

- The classes are **named after their purpose** (`font-bold`, `mb-2`, …): very clear, easy to remember, and no naming inconsistencies.
- That makes **UI creation very fast**. Testing things out and changing them is extremely **easy and quick**, right in the HTML. In some cases you don't even need design software like Figma or Adobe XD: you design directly in the browser.
- To be this quick, you need to **remember most of the classes**, so you don't have to look them up in the docs.

> **Good practice:** type the classes yourself instead of copying and pasting them. It's more typing, but that's how they stick.

### What you need to know first

The **basics of CSS**: the common properties, and the basics of **Flexbox**. You don't have to be a master, but the Tailwind classes essentially **are** CSS properties, so you need to understand the CSS behind them (for example Flexbox, to use the `flex` classes).

### The downside: a lot of classes

Many Tailwind sites have **a ton of classes in the HTML**. If you want to clean that up, you can create **your own custom classes** in a custom CSS file and use **directives** like **`@apply`** to apply Tailwind classes to them (shown later in the course).

---

## 3. Utility Classes: an Example

```html
<div class="max-w-xl mx-auto p-2">
  <h2 class="text-2xl font-bold mb-2">Title</h2>
</div>
```

| Class | What it handles | The CSS (v3) |
|---|---|---|
| `max-w-xl` | the **max width**, nothing else; `xl` is a size | `max-width: 36rem;` (576px) |
| `mx-auto` | the margin on the **x-axis** (right and left), set to `auto`: usually used to **center** the element | `margin-left: auto;`<br>`margin-right: auto;` |
| `p-2` | **padding** all around | `padding: 0.5rem;` (8px) |
| `text-2xl` | the **font size** | `font-size: 1.5rem;` (24px)<br>`line-height: 2rem;` (32px) |
| `font-bold` | the **font weight** | `font-weight: 700;` |
| `mb-2` | **margin bottom** | `margin-bottom: 0.5rem;` (8px) |

- Sizes like `xl` and `2` stand for a certain number of **rems or pixels**, and you can **change** them in Tailwind's **configuration**.
- In spacing classes like `p-` and `mb-`, the number counts steps of **0.25rem (4px)**: `p-2` = 2 × 4px = **8px**.

> **v4:** the same classes give the same sizes. The values come from **CSS variables** (`p-2` → `padding: calc(var(--spacing) * 2)` with `--spacing: 0.25rem`; `max-w-xl` → `max-width: var(--container-xl)` = 36rem), and `mx-auto` sets both side margins with one property: `margin-inline: auto`.

---

## 4. Tailwind vs Bootstrap

Bootstrap is the most popular CSS framework, it's been around for a while, and most others (Foundation, Materialize, …) are very similar to it. So "Bootstrap" here can mean any of them.

| | Tailwind | Bootstrap |
|---|---|---|
| Released | **2017**, relatively new; it's gaining a lot of traction | **2011**; you'll probably run into it more in real projects |
| Classes | **low-level** utility classes, for fast UI development | **higher-level**, component-based classes (alerts, navbars, cards, …), plus some utility classes |
| Look of the sites | more **flexibility and uniqueness**: there's no predefined design | sites often **look very similar**, especially when the developer doesn't configure anything (colors, …) |
| Customizing | **directives and functions**; the **Tailwind CLI** to set up your environment; or install it as a **PostCSS plugin** if you use something like webpack | **Sass**: change variables for colors and so on |
| Difficulty | **a bit more difficult**: the classes essentially **are** the CSS properties, so you have to understand the CSS (e.g. Flexbox for the `flex` classes) | you don't need to know that much CSS: you just remember the classes |
| Classes in the HTML | **a lot** | fewer (higher-level classes) |

Neither one is better or worse: being able to quickly create predefined components (Bootstrap) is great for a lot of projects.

---

## 5. Responsive & State Classes

Another strong point of Tailwind: **dynamic (conditional) classes**. Put a **prefix** and `:` in front of a class, and the class only applies under a condition: a **screen width** (responsive design) or a **state** of the element (like hover).

### Responsive prefixes

```html
<div class="flex flex-col md:flex-row">
```

| Class | What it does | The CSS (v3) |
|---|---|---|
| `flex` | display flex, that's all | `display: flex;` |
| `flex-col` | flex direction **column** (vertical) | `flex-direction: column;` |
| `md:flex-row` | on **medium screens and up**: a **row** (horizontal) | `@media (min-width: 768px) { flex-direction: row; }` |

So the items are stacked in a **column** on small screens, and sit in a **row** from 768px wide and up.

There are prefixes for different widths: small, medium, large, extra large (and 2xl), and you can even create your own. So it's rare that you have to write your own media queries.

| Prefix | Applies from (min width) |
|---|---|
| `sm:` | 640px |
| `md:` | 768px |
| `lg:` | 1024px |
| `xl:` | 1280px |
| `2xl:` | 1536px |

A class **without** a prefix applies on **all** screen sizes. A class **with** a prefix applies at that width **and up** (mobile first). So `md:` doesn't mean "only on medium screens".

> **v4:** the same widths, written in rem (`sm` = 40rem = 640px, `md` = 48rem, …). New breakpoints go in the CSS file (`@theme { --breakpoint-xs: 30rem; }`) instead of `tailwind.config.js`.

### State prefixes

```html
<a href="#" class="hover:text-blue-500">Link</a>
```

The text turns blue **only when the link is hovered**: the class doesn't take effect until the element is in the **hover state**. Tailwind turns the prefix into a `:hover` selector:

```css
/* hover:text-blue-500 in v3 (simplified) */
.hover\:text-blue-500:hover {   /* \: escapes the ":" in the class name */
  color: rgb(59 130 246);       /* blue-500 */
}
```

With these prefixes, you rarely ever have to leave the HTML for styling.

> **v4:** `hover:` only applies on devices that **can** hover (the rule is inside `@media (hover: hover)`), so tapping on a phone doesn't trigger it.

---

## 6. Tools

With Tailwind you work with **HTML and CSS** (plus a little frontend JavaScript later). Any text editor works; the extensions below are for **VS Code**.

**Node.js** comes with **npm**, which installs Tailwind (and other packages) in a real project. The sandbox doesn't need it: there, a `<script>` tag loads Tailwind ([§7](#7-the-sandbox--the-play-cdn)).

### VS Code extensions

| Extension | What it does |
|---|---|
| **Tailwind CSS IntelliSense** | **autocomplete**: shows the available class names as you type; **linting**: highlights errors in your CSS and HTML; **hover preview**: hover over a class to see its full CSS; highlights Tailwind's syntax in CSS files |
| **PostCSS Language Support** | Tailwind **directives** (like `@apply`) in a `.css` file get **squiggly lines** by default (`Unknown at rule @apply`), because VS Code's CSS support doesn't know them. With this extension they don't. It also adds other PostCSS support |
| **Live Server** | runs any HTML file on a local development server with **hot reload**: every change you save shows up in the browser right away |

> **Warning!** Tailwind CSS IntelliSense only turns on when it finds a Tailwind setup in the opened folder: a **`tailwind.config.js`** file (v3) or a **`.css` file with `@import "tailwindcss";`** (v4). A folder that only uses the Play CDN, like the sandbox, has neither, so **no suggestions show up**. An empty `tailwind.config.js` in the sandbox folder is enough, and it covers every page in that folder:
>
> ```js
> module.exports = {}
> ```
>
> Nothing to install: the extension falls back to its own copy of Tailwind (v3 for a config file). The browser never reads this file.

> **Tip:** instead of PostCSS Language Support, the IntelliSense extension can open `.css` files in its own **Tailwind CSS** language mode, which knows the Tailwind at-rules. In VS Code's `settings.json`: `"files.associations": { "*.css": "tailwindcss" }`.

### Emmet

**Emmet** lets you write HTML faster. It comes standard with VS Code (some other editors need it as a plugin). Type an abbreviation and press **Enter**:

| You type | You get |
|---|---|
| `h1` | `<h1></h1>` |
| `.text-xl` | `<div class="text-xl"></div>` (no tag name = a `div`) |
| `h1.text-3xl` | `<h1 class="text-3xl"></h1>` |
| `div{Item $}*10` | ten `<div>`s with the text `Item 1` … `Item 10` (`{}` = text, `$` = the number, `*10` = ten times) |

The downside: while you type class names in an Emmet abbreviation, Tailwind CSS IntelliSense **doesn't suggest them** by default. Turn that on with `"tailwindCSS.emmetCompletions": true` in `settings.json`.

---

## 7. The Sandbox & the Play CDN

### The sandbox

A **sandbox** = a set of files to look at certain aspects of Tailwind, one at a time. There's one folder per group of classes, each with a single `index.html`:

> utility-first example · colors · container & spacing · typography · sizing · layout & position · backgrounds & shadows · borders & border radius · filters · interactivity · breakpoints · column layouts · flexbox · grid · transform & transitions · animation · customization & config · dark mode

- At the **bottom of each file**, a comment lists **all the available classes** of that group with the CSS they set, because not every class gets a demo (many are just different sizes). It's like having the documentation right in the file. For example, at the bottom of the typography page:

  ```
  text-xs     font-size: 0.75rem; /* 12px */
  text-sm     font-size: 0.875rem; /* 14px */
  text-base   font-size: 1rem; /* 16px */
  ...
  ```

- Two versions: **done** (the finished pages) and **starter** (the same pages with only these comments: you write the HTML along with the lectures).
- An `index.html` in the root has **links to all the pages**.

**Setup:**

1. Get the **starter** version: clone the repository, or download the zip.
2. Copy it somewhere (e.g. your desktop), rename it to `tailwind-sandbox`, and open that folder in your text editor.
3. Open `index.html` with **Live Server** (right-click → *Open with Live Server*). You can also just open the HTML files directly from your file system.

### The Play CDN

There are a few ways to set up Tailwind. The sandbox uses the simplest one: the **Play CDN**, one `<script>` tag in the `<head>` of each page:

```html
<head>
  <script src="https://cdn.tailwindcss.com"></script>
</head>
```

The script is a JavaScript version of Tailwind that runs **in the browser**: it finds the classes used on the page and creates their CSS on the fly. That's fine for learning, but **not recommended for production** (it's about 400 KB of JavaScript, and the CSS is created again on every page load). The script even prints a warning in the browser console:

```
cdn.tailwindcss.com should not be used in production. To use Tailwind CSS in production, install it as a PostCSS plugin or use the Tailwind CLI: https://tailwindcss.com/docs/installation
```

The other ways (used later in the course) are the **Tailwind CLI**, or Tailwind as a **PostCSS plugin** with a build tool like **webpack**. They give a better environment, where you can also customize Tailwind.

> **v4:** the Play CDN tag is `<script src="https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4"></script>`, also "for development purposes only". `https://cdn.tailwindcss.com` still serves v3 (3.4.17), so the sandbox works as it is. The v4 installation guides: **Vite**, **PostCSS**, the **Tailwind CLI**, and framework guides.

---

## 8. Cheat Sheet

```html
<!-- Play CDN: learning only, not for production -->
<script src="https://cdn.tailwindcss.com"></script>                          <!-- v3 (the course) -->
<script src="https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4"></script>  <!-- v4 -->

<!-- utility classes: one class ≈ one CSS property -->
<div class="max-w-xl mx-auto p-2">                <!-- max-width 36rem · margin left & right auto (center) · padding 0.5rem -->
  <h2 class="text-2xl font-bold mb-2">Title</h2>  <!-- font-size 1.5rem · font-weight 700 · margin-bottom 0.5rem -->
</div>

<!-- prefixes = conditional classes -->
<div class="flex flex-col md:flex-row">           <!-- a column, then a row from 768px (md) up -->
<a href="#" class="hover:text-blue-500">Link</a>  <!-- blue only while hovered -->
```

```
spacing        p-2 = 2 × 0.25rem = 0.5rem (8px)
               p- padding all around · mx- margin left & right · mb- margin bottom
breakpoints    sm 640 · md 768 · lg 1024 · xl 1280 · 2xl 1536 (px, min-width)
               no prefix = all sizes · md: = from md UP (mobile first)

Emmet          .text-xl        → <div class="text-xl"></div>
               h1.text-3xl     → <h1 class="text-3xl"></h1>
               div{Item $}*10  → 10 divs: Item 1 … Item 10

VS Code        Tailwind CSS IntelliSense   autocomplete · linting · hover = full CSS
                 needs tailwind.config.js (v3) or a .css with @import "tailwindcss" (v4)
                 CDN-only folder → add an empty tailwind.config.js: module.exports = {}
                 "tailwindCSS.emmetCompletions": true → suggestions in Emmet abbreviations
               PostCSS Language Support    no squiggly lines on directives like @apply
               Live Server                 local server + hot reload
```

**Summary:** Tailwind is a **utility-first** CSS framework: small classes that each set one CSS property (`max-w-xl`, `mx-auto`, `p-2`, `text-2xl`, `font-bold`, `mb-2`), combined in the HTML to build your own design instead of using Bootstrap-style ready-made components; prefixes like `md:` (from 768px up) and `hover:` make classes conditional, so you rarely write CSS or media queries. The course uses **v3** (v4 keeps the same concepts), and the sandbox loads Tailwind with the **Play CDN** script tag, which is for learning, not production.
