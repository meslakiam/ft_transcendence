'use strict';
// Exercise 16.10 — Throwing errors manually
// Read exercise.md first. The country API must be running. Open with Live Server.

const API = 'http://localhost:5000/countries/v5';
const countriesContainer = document.querySelector('.countries');
const form = document.querySelector('.search');
const input = document.querySelector('.search__input');
const btn = document.querySelector('.btn-country');
const message = document.querySelector('.message');

// Shows one country card (finished — you only call it)
const renderCountry = function (data, className = '') {
  const html = `
    <article class="country ${className}">
      <img class="country__img" src="${data.flag.url_svg}" alt="Flag of ${data.names.common}" />
      <div class="country__data">
        <h3 class="country__name">${data.names.common}</h3>
        <h4 class="country__region">${data.region}</h4>
        <p class="country__row"><span>👫</span>${(+data.population / 1000000).toFixed(1)}M people</p>
        <p class="country__row"><span>🗣️</span>${data.languages[0].name}</p>
        <p class="country__row"><span>💰</span>${data.currencies[0].name}</p>
      </div>
    </article>`;
  countriesContainer.insertAdjacentHTML('beforeend', html);
  countriesContainer.style.opacity = 1;
};

// Shows an error on the page (finished)
const renderError = function (msg) {
  message.textContent = msg;
  message.classList.add('message--error');
};

// TODO Task 1 — check response.ok and throw

// TODO Task 2 — a getJSON helper

// TODO Task 3 — country and neighbour with getJSON

// TODO Task 4 — no neighbour is an error too

// TODO Task 5 — search from the form
