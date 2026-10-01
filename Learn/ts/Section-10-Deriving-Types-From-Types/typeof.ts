let userName = "alae";

console.log(typeof userName);

type UserName = typeof userName;

const settings = {
    difficulty: 'easy',
    minLevel: 10,
    didStart: false,
    players: ["player1", "player2","player3","player4",]
};

type Setting = typeof settings;

function printSettings(settings: Setting) {
    console.log(settings);
}


printSettings(settings);