'use strict';
// Exercise 16.24 — Clean asynchronous code: refactor the old code
// Read exercise.md first. The country API must be running. Open with Live Server.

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

// ---------- OLD CODE: it works, but it breaks all 4 rules of S16 §24 ----------
function showTwoCountries(a, b) {
  const r1 = new XMLHttpRequest();
  r1.open('GET', `${API}/names.common/${a}`);
  r1.send();
  r1.addEventListener('load', function () {
    const d1 = JSON.parse(this.responseText).data.objects[0];
    renderCountry(d1);

    const r2 = new XMLHttpRequest();
    r2.open('GET', `${API}/names.common/${b}`);
    r2.send();
    r2.addEventListener('load', function () {
      const d2 = JSON.parse(this.responseText).data.objects[0];
      renderCountry(d2);

      setTimeout(function () {
        message.textContent = `Loaded ${d1.names.common} and ${d2.names.common}`;
      }, 1000);
    });
  });
}

btn.addEventListener('click', function () {
  showTwoCountries('morocco', 'spain');
});
// ---------- END OF OLD CODE ----------

// TODO Task 1 — find what's wrong (in comments)

// TODO Task 2 — promisify

// TODO Task 3 — async / await

// TODO Task 4 — in parallel

// TODO Task 5 — handle the errors

// TODO Task 6 — swap it in
