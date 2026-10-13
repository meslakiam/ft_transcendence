# 02.06 — Answers

Fill every `…`. The tasks are in [exercise.md](exercise.md).

## Task 4 — A `data-` attribute

| Question | Answer |
|---|---|
| The error code | NG8002 |
| The error message | Can't bind to 'data-species' since it isn't a known property of 'article'. Find more at https://next.angular.dev/errors/NG8002 [plugin angular-compiler] |
| Why does property binding fail here? | because it has no equally-named property |
| The attribute you see on the `<article>` when you inspect it | data-species="cat" |

## Task 5 — Next week's pet

| Question | Answer |
|---|---|
| Which bindings changed when `pet` became `NEXT_PET`? | all the values in card are changed, but  we just change pet nothing else  |
| Did you change the template for that? | no |

## Bonus

| Question | Answer |
|---|---|
| Why is `[src]` the usual way? | usually only use string interpolation **between tags** |
