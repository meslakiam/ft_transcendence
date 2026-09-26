'use strict';

const btn = document.querySelector('.btn-country');
const countriesContainer = document.querySelector('.countries');
const errorContainer = document.querySelector('.error');

// NEW COUNTRIES API URL (use instead of the URL shown in videos):
// https://restcountries.com/v2/name/portugal

// NEW REVERSE GEOCODING API URL (use instead of the URL shown in videos):
// https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lng}

///////////////////////////////////////

//create html element for country data


function getCountryHtml(response) {
  return `<article class="country">
    <img class="country__img" src="${response.flag.url_svg}" />
    <div class="country__data">
      <h3 class="country__name">${response.names.common}</h3>
      <h4 class="country__region">${response.region}</h4>
      <p class="country__row"><span>👫</span>People: ${(response.population / 1000000).toFixed(2)}M</p>
      <p class="country__row"><span>🗣️</span>LANG: ${response.languages[0].name}</p>
      <p class="country__row"><span>💰</span>CUR: ${response.currencies.code}</p>
    </div>
  </article>`
}

function renderError(message) {
  errorContainer.textContent = message;
  errorContainer.style.opacity = 1;
  setTimeout(() => {
    errorContainer.style.opacity = 0;
  }, 10000);
}
/*
function renderResponseHandler(country, maxNeighbors, neighborCount) {
  //parse the response
  const [response] = JSON.parse(this.responseText).data.objects;
  
  //handle the case where no data is found
  if (!response) {
    console.log(`No data found for ${country}`);
    return;
  }

  //render the response
  const html = getCountryHtml(response);
  countriesContainer.insertAdjacentHTML('beforeend', html);
  countriesContainer.style.opacity = 1;
  
  //get the neighbors of the country
  if (neighborCount < maxNeighbors) {
    response.borders.forEach(neighbor => {
      getCountryData(neighbor,  maxNeighbors, neighborCount + 1, 'codes.alpha_3');
    });
  }
}

//my implementation of get country data with neighbor
function getCountryData(country, maxNeighbors = 2, neighborCount = 0, searchBy = 'names.common') {
  //create a request
  const request = new XMLHttpRequest();
  request.open("GET", `https://api.restcountries.com/countries/v5/${searchBy}/${country}`);
  request.setRequestHeader("Authorization", "key");
  request.send();

  //add an event listener to the request
  request.addEventListener("load", () => {
    renderResponseHandler.call(request, country, maxNeighbors, neighborCount);
  });
}

// getCountryData('Portugal');
// getCountryData('United States');
// getCountryData('germany');

//my implementation of a timeout function with nested callbacks
function myTimeoutCallback(maxTime, timePassed = 1) {
  if (timePassed > maxTime) 
    return;

  setTimeout(() => {
    console.log(`${timePassed} second passed`);
    myTimeoutCallback(maxTime, timePassed + 1);
  }, 1000);
}
// myTimeoutCallback(10);
*/

// 263. Promises and the Fetch API


//the old way to make an API request
// const request = new XMLHttpRequest();
// request.open("GET", `https://api.restcountries.com/countries/v5/${searchBy}/${country}`);
// request.setRequestHeader("Authorization", "key");
// request.send();


// const request = fetch(`https://api.restcountries.com/countries/v5/names.common/morocco`, {
//   headers: {
//     Authorization: 'key',
//   },
// });
// console.log(request);
/*
const renderdCountries = [];
function renderResponseHandler2(data, country, maxNeighbors, neighborCount) {
  if (renderdCountries.includes(country)) {
    console.log(`Country ${country} already rendered`);
    return;
  }
  renderdCountries.push(country);
  
  //parse the response
  const [response] = data.objects;
  
  //handle the case where no data is found
  if (!response) {
    console.log(`No data found for ${country}`);
    return;
  }

  //render the response
  const html = getCountryHtml(response);
  countriesContainer.insertAdjacentHTML('beforeend', html);
  countriesContainer.style.opacity = 1;
  
  // get the neighbors of the country
  if (neighborCount < maxNeighbors) {
    response.borders.forEach(neighbor => {
      getCountryData2(neighbor,  maxNeighbors, neighborCount + 1, 'codes.alpha_3');
    });
  }
}

function getCountryData2(country, maxNeighbors = 2, neighborCount = 0, searchBy = 'names.common') {

  const options = { 
    headers: {
      Authorization: 'key',
    },
  };


  fetch(`https://api.restcountries.com/countries/v5/${searchBy}/${country}`, options)
    .then(response => response.json())
    .then(response => renderResponseHandler2(response.data, country, maxNeighbors, neighborCount));
}

getCountryData2('morocco');
*/

// 265. Chaining Promises


// How I will create that on my function
/*
function getCountryData(country, searchBy = 'names.common', showNeighbor = true) {
  fetch(`http://localhost:5000/countries/v5/${searchBy}/${country}`)
    .then(response => response.json())
    .then(data => {
      const [response] = data.data.objects;
      const html = getCountryHtml(response);
      countriesContainer.insertAdjacentHTML('beforeend', html);
      countriesContainer.style.opacity = 1;

      if (!showNeighbor || !response.borders) 
        return;
      response.borders.forEach(neighbor => {
        getCountryData(neighbor, "codes.alpha_3", false);
      });
    });
}

getCountryData('morocco');
*/

function renderCountry(response) {
  const html = getCountryHtml(response);
  countriesContainer.insertAdjacentHTML('beforeend', html);
  countriesContainer.style.opacity = 1;
}


function getCountryData(country) {
  const neighborPromises = [];

  fetch(`http://localhost:5000/countries/v5/names.common/${country}`)
    .then(response => {
      if (!response.ok) {
        throw new Error(`Country: "${country}" not found (${response.status})`);
      }
      return response.json();
    })
    .then(data => {
      const [response] = data.data.objects;
      renderCountry(response);

      response.borders.forEach(neighbor => {
        neighborPromises.push(fetch(`http://localhost:5000/countries/v5/codes.alpha_3/${neighbor}`));
      });
      return neighborPromises;
    }).then(neighborPromises => { 
      neighborPromises.forEach(promise => { 
        promise.then(response => response.json())
        .then(data => {
          const [response] = data.data.objects;
          renderCountry(response);
        });
      })
    }).catch(err => renderError(`${err.message}.`));
}

btn.addEventListener('click', () => {
  getCountryData('morocco');
});

// getCountryData('morocco');
// getCountryData('wrongCountry');


// console.log('Test start');
function runTimer(maxRun, runCount = 0) {
  if (maxRun <= runCount) return;

  setTimeout(() => {
    console.log(`0 sec timer ${runCount + 1}`)
    runTimer(maxRun, runCount + 1);
  }, 0);
}

function runPromise(maxRun, runCount = 0) {
  if (maxRun <= runCount) return;

  Promise.resolve(`resolve promise ${runCount + 1}`)
  .then((res) => {
    console.log(res);
    runPromise(maxRun, runCount + 1);
  });
}

// runTimer(100)
// runPromise(100);

//271. Building a Simple Promise
// const lottery = new Promise((resolve, reject) => {

//   // console.log("Lottery draw is happening");
//   setTimeout(() => {
//     const fail = Math.random() < 0.5 || Math.random() < 0.5 || Math.random() < 0.5 || Math.random() < 0.5;
//     if (fail) {
//       reject(`you lost your money`);
//     } else {
//       resolve(`you win`);
//     }
//   }, 2000);
// });
  

// lottery.then(response => console.log(response))
//   .catch(response => console.log(response));


function wait(seconds) {
  return new Promise(resolve => setTimeout(resolve, seconds * 1000));
} 

// wait(5)
//   .then(() => {
//     console.log("I wait 5 seconds");
//     return wait(3);
//   })
//   .then(() => console.log(`I wait another 3 seconds`));


async function whereAmI(country) {
  try {
    const response = await fetch(`http://localhost:5000/countries/v5/names.common/${country}`);
    if (!response.ok) {
      throw new Error(`Country: "${country}" not found (${response.status})`);
    }
    const data = await response.json();
    const [countryData] = data?.data?.objects;
    if (!countryData) {
      throw new Error(`Country: "${country}" Error: (${response.status})`);
    }
    renderCountry(countryData)
    console.log(`2: whereAmI(${country}) function done `);
    return country;
  } catch (err) {
    console.log(err);
    renderError(`${err.message}.`);
  }
}

console.log(`1: try to render country data.`);

// (async function() {
//   await Promise.all(
//     whereAmI("portugal"), 
//     whereAmI("morocco"), 
//     whereAmI("germany"), 
//     whereAmI("United States"),
//     whereAmI("aa")
//   );

//   console.log(`3: whereAmI is called.`);
// })();

// 278. Other Promise Combinators: race, allSettled and any

// Promise.race

// (async function() {
//   try {
  
//     const res =  await Promise.race([
//       whereAmI("portugal"), 
//       whereAmI("morocco"), 
//       whereAmI("germany"), 
//       whereAmI("United States")
//     ]);

//     console.log(`3: whereAmI is called.`);
//     console.log(res);
//   } catch (err) {
//     console.log(err);
//     renderError(`${err.message}.`);
//   }

  
// })()


// Promise.allSettled([whereAmI("portugal"), 
//       whereAmI("morocco"), 
//       whereAmI("germany"), 
//       whereAmI("United States"),
//       whereAmI("aa")])
//       .then(res => console.log(res));

// Promise.any([whereAmI("portugal"), 
//       whereAmI("morocco"), 
//       whereAmI("germany"), 
//       whereAmI("United States"),
//       whereAmI("aa")])
//       .then(res => console.log(res));