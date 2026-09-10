'use strict';

const modal = document.querySelector(".modal");
const overlay = document.querySelector(".overlay");
const showModalButtons = document.querySelectorAll(".show-modal");
const closeModal = document.querySelector(".close-modal");

const hideElements = function() {
    modal.classList.add("hidden");
    overlay.classList.add("hidden");
}

const showElements = function() {
    modal.classList.remove("hidden");
    overlay.classList.remove("hidden");
}

function addEvent(elements, func) {
    for(let i = 0; i < elements.length; i++) {
        elements[i].addEventListener('click', func);
    }
}

// add click event to show hidden elements
addEvent(showModalButtons, showElements);

// add click event to hide elements
addEvent([closeModal, overlay], hideElements);

document.addEventListener('keydown', function(e) {
    if (e.key === "Escape") {
        hideElements();
    }
})
