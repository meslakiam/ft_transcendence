'use strict';
// Exercise 16.18 — Error handling with try...catch
// Read exercise.md first. The country API must be running, and you need internet. Open with Live Server.

const API = 'http://localhost:5000/countries/v5';
const GEO = 'https://api.bigdatacloud.net/data/reverse-geocode-client';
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

// Shows an error on the page (finished)
const renderError = function (msg) {
  message.textContent = msg;
  message.classList.add('message--error');
};

// A colleague's function: it has a bug (Task 4)
const countryFromCoords = async function (lat, lng) {
  const resGeo = await fetch(`${GEO}?latitude=${lat}&longitude=${lng}`);
  if (!resGeo.ok) throw new Error('Problem getting location data');
  const dataGeo = await resGeo.json();

  const res = await fetch(`${API}/codes.alpha_2/${dataGeo.countryCode}`);
  if (!resGeo.ok) throw new Error('Problem getting country');
  const data = await res.json();
  renderCountry(data.data.objects[0]);
};

// TODO Task 1 — try...catch with normal code

// TODO Task 2 — showCountry with try...catch

// TODO Task 3 — what lands in catch?

// TODO Task 4 — find the bug in countryFromCoords
