# 02.03 — Answers

Fill every `…`. The tasks are in [exercise.md](exercise.md).

## Task 1 — Global styles

| Question | Answer |
|---|---|
| Why does one rule in `styles.css` change both components? | becuase the src/style.css is the globale css file of the app and we can see that in `angular.json --> "styles": [ "src/styles.css" ]` |

## Task 2 — The postcard's own styles

| Question | Answer |
|---|---|
| The setting you added to `postcard.ts` | one @Component I add styleUrl: './postcard.css'  |
| Which `h2` is green? Which one stays grey? | the h2 of postcard is greep and the h2 of the app is grey  |
| Why? | beause we have a globale style and components style and the compoent style override the globale style |

## Task 3 — A second style file

| Question | Answer |
|---|---|
| The setting in `postcard.ts` now |styleUrls: ['./postcard.css', './postcard-stamp.css']  |

## Task 4 — The images

| Question | Answer |
|---|---|
| Full path of `lisbon.svg` in the project | to refrence the img in html we must write assets/postcards/lisbon.svg as path and it's in public/assets/postcards/lisbon.svg  |
| Full path of `stamp.svg` in the project | to refrence the img in html we must write assets/stamp as path and it's in public/assets/stamp.svg |
| Why did you have to restart the server? | because the server can only serve the images was there before start |
