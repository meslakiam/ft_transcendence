'use strict';
// Exercise 16.05 — Welcome to callback hell
// Read exercise.md first. The country API must be running. Open with Live Server.

const API = 'http://localhost:5000/countries/v5';
const countriesContainer = document.querySelector('.countries');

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

// TODO Task 1 — a country, then its neighbour

// TODO Task 2 — one more level

// TODO Task 3 — an island

// TODO Task 4 — the timer pyramid

// TODO Task 5 — escape with recursion

// TODO Task 6 — why is it hell? (in comments)
