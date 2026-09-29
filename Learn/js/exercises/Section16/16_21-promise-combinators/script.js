'use strict';
// Exercise 16.21 — Other promise combinators: race, allSettled and any
// Read exercise.md first. The country API must be running. Open with Live Server, and the console (F12).
// Run ONE task at a time (comment out the others): most of them wait for the API.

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

// From 16.10: fetch + ok check + json (finished)
const getJSON = function (url, errorMsg = 'Country not found') {
  return fetch(url).then(response => {
    if (!response.ok) throw new Error(`${errorMsg} (${response.status})`);
    return response.json();
  });
};

// A short way to ask for a country by name
const country = name => getJSON(`${API}/names.common/${name}`);

// TODO Task 1 — the 4 combinators on instant promises

// TODO Task 2 — race: the first to settle

// TODO Task 3 — race against a timeout

// TODO Task 4 — allSettled: keep what worked

// TODO Task 5 — any: the first success
