'use strict';
// Exercise 16.09 — Handling rejected promises
// Read exercise.md first. The country API must be running (you'll stop it on purpose later). Open with Live Server.

const API = 'http://localhost:5000/countries/v5';
const countriesContainer = document.querySelector('.countries');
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

// TODO Task 1 — start on a click

// TODO Task 2 — way 1: a 2nd callback in then

// TODO Task 3 — way 2: one catch at the end

// TODO Task 4 — finally

// TODO Task 5 — no catch at all (console)

// TODO Task 6 — a 404 is not a rejection
