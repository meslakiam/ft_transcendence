'use strict';

/*
console.log(document.querySelector(".message").textContent);


document.querySelector(".number").textContent = 25;
document.querySelector(".score").textContent = 11;

document.querySelector(".guess").value = 12;
console.log(document.querySelector(".guess").value);
*/

const defaultScore = 20;

let secretNumber = Math.trunc(Math.random() * 20) + 1;
let score = defaultScore;
let highestScore = 0;

document.querySelector(".score").textContent = score;

document.querySelector(".check").addEventListener('click', function() {
    //when the play already loose the game
    if (score === 0)
        return;

    const strGuess = document.querySelector(".guess").value;

    //when the player doesn't enter a number
    if (!strGuess) {
        document.querySelector(".message").textContent = `No number!`;
        return;
    }

    //when the player enter a number
    document.querySelector(".message").textContent = `Your number is: ${strGuess}`;
    const guess = Number(strGuess);

    //when the player win the game
    if (guess === secretNumber) {
        document.querySelector(".message").textContent = "Correct Number!";
        document.querySelector('body').style.backgroundColor = "#60b347";
        document.querySelector(".number").style.width = "30rem"
        document.querySelector(".number").textContent = secretNumber;
        if (highestScore < score) {
            highestScore = score;
            document.querySelector(".highscore").textContent = score;
        }
        return;
    } 

    //when the player loose the turn
    const msg = guess > secretNumber ? "Too high Number!" : "Too low Number!";
    document.querySelector(".message").textContent = msg;
    
    score--;
    document.querySelector(".score").textContent = score;

    //when the player loose the game
    if (score === 0) {
        document.querySelector(".message").textContent = "You last the game!"; 
    }
})


document.querySelector(".again").addEventListener("click", function () {
    //reset the game
    secretNumber = Math.trunc(Math.random() * 21);
    score = defaultScore;
    document.querySelector(".score").textContent = score;
    document.querySelector(".message").textContent = "Start guessing...";
    document.querySelector('body').style.backgroundColor = "#222";
    document.querySelector(".number").textContent = "?";
    document.querySelector(".number").style.width = "15rem"
    document.querySelector(".guess").value = '';
})