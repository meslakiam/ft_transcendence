// Exercise 02.20 TS — Task 1: sort these 11 lines, then compare with dist/sort.js
// index.html doesn't load this file: it's only here to be compiled and compared.
// Write after each line: T (type world: gone from dist/sort.js), V (value world: kept as it is)
// or M (mixed: the line stays, but a TypeScript part of it is gone).

type Sky = 'sunny' | 'rainy'; // 1 →
interface Forecast { city: string; tempC: number; sky: Sky; hasUmbrella: boolean } // 2 →
const ifrane: Forecast = { city: 'Ifrane', tempC: 6, sky: 'rainy', hasUmbrella: false }; // 3 →
function toF(c: number): number { return c * 9 / 5 + 32; } // 4 →
enum Unit { C, F } // 5 →
const card = document.querySelector<HTMLElement>('.card')!; // 6 →
const advice = ifrane.tempC < 10 ? 'jacket' : 't-shirt'; // 7 →
type Advice = typeof advice; // 8 →
console.log(typeof advice, toF(ifrane.tempC), Unit.F, card); // 9 →
declare const API_KEY: string; // 10 →
const umbrellaNeeded = (ifrane.sky === 'rainy' && !ifrane.hasUmbrella) satisfies boolean; // 11 →

// `export {}` makes this file a module: its names don't clash with the names in app.ts.
export {};
