# 02.05 — Answers

Fill every `…`. The tasks are in [exercise.md](exercise.md).

## Task 2 — Show the values

| Question | Answer |
|---|---|
| The error code for `{{ book.publisher }}` | TS2339 |
| What the error message says, in your words | Property 'publisher' does not exist on type '{ title: string; author: string; genre: string; year: number; pages: number; copies: number; }'. [plugin angular-compiler] |

## Task 4 — Tomorrow's book

| Question | Answer |
|---|---|
| The line you changed to show tomorrow's book | in BookCard class from book = data.BOOK_OF_THE_DAY to book = data.TOMORROWS_BOOK  |
| With `private libraryName`: does the build complain? | no |
| With `private libraryName`: does the page still show the name? | yes it show |
