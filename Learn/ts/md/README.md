# Understanding TypeScript — study notes

> Quick-revision notes for each section of *Understanding TypeScript* (Maximilian Schwarzmüller, Academind). Each file starts with a list of its sources and its own table of contents, and ends with a cheat sheet. Course repo: `https://github.com/mschwarzmueller/understanding-typescript-resources`.

## Sections

| # | Section | Main topics |
|---|---|---|
| 1 | [Getting Started](TS_S01.md) | What TypeScript is (JavaScript superset, strict and static typing), why use it (the price calculator bug, type annotations, catching errors early), installing the compiler, compiling with `tsc`, what the compiled `.js` looks like, VS Code setup |
| 2 | [TypeScript Basics & Basic Types](TS_S02.md) | Type assignment vs inference, built-in types, `any`, union types, arrays & `Array<>`, tuples, object types, `{}`, `Record`, enums, literal types, type aliases, return types, `void`, `never`, function types, `null`/`undefined`, type narrowing, `!`, `?.`, `as`, `unknown`, optional `?`, `??` |
| 3 | [The TypeScript Compiler & its Configuration](TS_S03.md) | `tsconfig.json` & `tsc --init`, `target`, `lib`, `module`, `rootDir` & `include`, `allowJs`/`checkJs`, `outDir`, `sourceMap`, `noEmit`, `noEmitOnError`, `strict` & its options, code quality checks (`noUnusedLocals`, …), an example config, compiling the project with `tsc`, watch mode, `@types/node` & DefinitelyTyped |
| 4 | [TypeScript Essentials: Demo Project](TS_S04.md) | An investment calculator run with Node.js: project setup with `tsc --init`, one object parameter instead of a long parameter list, object type aliases for the input & output data, an array of a custom type, a union return type (`InvestmentResult[] \| string`), a typed empty array, a `typeof` type guard & narrowing, an explicit type on an object value, compiling with `tsc` & running with `node` |
| 5 | [Next-generation JavaScript & TypeScript](TS_S05.md) | An optional JavaScript refresher: `let` & `const` (block scope vs `var`), arrow functions & their short forms (a function type for a parameter without `()`), default parameters (always last), the spread operator for arrays & objects (shallow copy), rest parameters (`number[]` & tuples), array & object destructuring (rest element, renaming with `:`), compiling modern syntax to older JavaScript (`target` `es6` vs `es5`, `lib`) |

Only the TypeScript content goes in the notes; welcome, community and "how to take this course" lectures are skipped. The instructor's code is in [../understanding-typescript-resources-main/](../understanding-typescript-resources-main/): `code/` has the snapshots for each section, `attachments/` has the starting projects, and `other/typescript-slides.pdf` has the slides.
