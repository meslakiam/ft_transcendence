'use strict';
// Exercise 16.20 — Running promises in parallel
// Read exercise.md first. The country API must be running. Open with Live Server, DevTools → Network open.

const API = 'http://localhost:5000/countries/v5';
const countriesContainer = document.querySelector('.countries');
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

// From 16.10: fetch + ok check + json (finished)
const getJSON = function (url, errorMsg = 'Country not found') {
  return fetch(url).then(response => {
    if (!response.ok) throw new Error(`${errorMsg} (${response.status})`);
    return response.json();
  });
};

// Seconds since a start time, rounded
const secondsSince = start => Math.round((Date.now() - start) / 1000);

// TODO Task 1 — in sequence

// TODO Task 2 — the waterfall (in comments)

// TODO Task 3 — in parallel with Promise.all

// TODO Task 4 — one fails, all fail

// TODO Task 5 — the missing brackets (console)
