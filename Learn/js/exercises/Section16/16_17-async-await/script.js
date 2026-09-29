'use strict';
// Exercise 16.17 — Consuming promises with async/await
// Read exercise.md first. The country API must be running, and you need internet. Open with Live Server.

const API = 'http://localhost:5000/countries/v5';
const GEO = 'https://api.bigdatacloud.net/data/reverse-geocode-client';
const countriesContainer = document.querySelector('.countries');
const btn = document.querySelector('.btn-country');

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

// From 16.15
const getPosition = function () {
  return new Promise(function (resolve, reject) {
    navigator.geolocation.getCurrentPosition(resolve, reject);
  });
};

// TODO Task 1 — showCountry with await

// TODO Task 2 — it doesn't block

// TODO Task 3 — the same thing with then (in comments)

// TODO Task 4 — whereAmI with await

// TODO Task 5 — where await is allowed

// TODO Task 6 — the destructuring trap
