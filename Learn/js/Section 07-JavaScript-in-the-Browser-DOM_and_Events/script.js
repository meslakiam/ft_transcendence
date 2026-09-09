'use strict';

/*
console.log(document.querySelector(".message").textContent);


document.querySelector(".number").textContent = 25;
document.querySelector(".score").textContent = 11;

document.querySelector(".guess").value = 12;
console.log(document.querySelector(".guess").value);
*/

const secretNumber = Math.trunc(Math.random() * 21);
let score = 20;

document.querySelector(".number").textContent = secretNumber;
document.querySelector(".score").textContent = score;

document.querySelector(".check").addEventListener('click', function() {
    if (score === 0)
        return;
    const strGuess = document.querySelector(".guess").value;
    if (!strGuess) {
        document.querySelector(".message").textContent = `No number!`;
        return;
    }
    document.querySelector(".message").textContent = `Your number is: ${strGuess}`;
    const guess = Number(strGuess);
    if (guess === secretNumber) {
        document.querySelector(".message").textContent = "Correct Number!";
        document.querySelector('body').style.backgroundColor = "#60b347";
        document.querySelector(".number").style.width = "30rem"
        return;
    } else if (guess > secretNumber) {
        document.querySelector(".message").textContent = "Too hight Number!";
    } else if (guess < secretNumber) {
        document.querySelector(".message").textContent = "Too low Number!"; 
    }
    score--;
    document.querySelector(".score").textContent = score;
    if (score === 0) {
        document.querySelector(".message").textContent = "You last the game!"; 
    }
})
