"use strict";
let userName = "alae";
console.log(typeof userName);
const settings = {
    difficulty: 'easy',
    minLevel: 10,
    didStart: false,
    players: ["player1", "player2", "player3", "player4",]
};
function printSettings(settings) {
    console.log(settings);
}
printSettings(settings);
