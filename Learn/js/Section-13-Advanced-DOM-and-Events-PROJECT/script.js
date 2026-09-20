'use strict';

///////////////////////////////////////
// Modal window

const modal = document.querySelector('.modal');
const overlay = document.querySelector('.overlay');
const btnCloseModal = document.querySelector('.btn--close-modal');
const btnsOpenModal = document.querySelectorAll('.btn--show-modal');

const openModal = function (e) {
  e.preventDefault();
  modal.classList.remove('hidden');
  overlay.classList.remove('hidden');
};

const closeModal = function () {
  modal.classList.add('hidden');
  overlay.classList.add('hidden');
};

btnsOpenModal.forEach(btn => btn.addEventListener('click', openModal));

btnCloseModal.addEventListener('click', closeModal);
overlay.addEventListener('click', closeModal);

document.addEventListener('keydown', function (e) {
  if (e.key === 'Escape' && !modal.classList.contains('hidden')) {
    closeModal();
  }
});
///////////////////////////////////////
//

let counter = 0;

// 198. Selecting, Creating, and Deleting Elements
function clean(obj) {
  let out = {};
  for (const k in obj) {
    if (obj[k] != null && typeof obj[k] !== 'function' && (typeof obj[k] !== 'string' || obj[k].trim() !== '')) 
      out[k] = obj[k];
  }
  return out;
}

// 200. Implementing Smooth Scrolling

const btnScrollTo = document.querySelector(".btn--scroll-to");
const section1 = document.querySelector("#section--1")

btnScrollTo.addEventListener("click", (e) => {
  const s1Coordinate = section1.getBoundingClientRect();
  section1.scrollIntoView({behavior: "smooth"});  
});

//204. Event Delegation: Implementing Page Navigation

// document.querySelectorAll(".nav__link").forEach((el) => {
//   el.addEventListener("click", function(e) {
//     e.preventDefault();
//     const id = this.getAttribute("href");
//     const targetElement = document.querySelector(id);
//     targetElement.scrollIntoView({behavior: "smooth"});
//   })
// })

document.querySelector(".nav__links").addEventListener("click", function(e) {
  if (!e.target.classList.contains("nav__link")) {
    return;
  }
  e.preventDefault();
  const id = e.target.getAttribute("href");
  const targetElement = document.querySelector(id);
  targetElement.scrollIntoView({behavior: "smooth"});
})

// 206. Building a Tabbed Component

const parentTabBtns = document.querySelector(".operations__tab-container");
const parent = parentTabBtns.parentElement;

function activeTab(el) {
  const btnTab = el.target.closest(".operations__tab");
 
  if (!btnTab?.classList.contains("operations__tab") || btnTab.classList.contains("operations__tab--active"))
    return;

  parentTabBtns.querySelector(".operations__tab--active")?.classList.remove("operations__tab--active");
  parent.querySelector(".operations__content--active")?.classList.remove("operations__content--active");

  const contentTab = parent.querySelector(`.operations__content--${btnTab.dataset.tab}`);
  
  btnTab.classList.add("operations__tab--active");
  contentTab.classList.add("operations__content--active");
}

document.querySelector(".operations__tab-container").addEventListener('click', activeTab);

//207. Passing Arguments to Event Handlers
const nav = document.querySelector(".nav");
const links = nav.querySelectorAll(".nav__link");
const logo = nav.querySelector("img");

function hoverEffect(el, opacity) {
  if (!el.target.classList.contains("nav__link")) 
    return;

  links.forEach(link => {
    if (link === el.target) {
      return;
    }
    link.style.opacity = opacity;
  });

  logo.style.opacity = opacity;
}

nav.addEventListener("mouseover", hoverEffect.bind(0.5));
nav.addEventListener("mouseout", hoverEffect.bind(1));

// 208. Implementing a Sticky Navigation: The Scroll Event
/*
const stickyStart = document.querySelector("#section--1")
window.addEventListener('scroll', () => {
  const rect = stickyStart.getBoundingClientRect();

  if (rect.top <= 0 ) {
    nav.classList.add("sticky")
  } else {
    nav.classList.remove("sticky")
  }
});
*/
// 209. A Better Way: The Intersection Observer API
const header = document.querySelector('.header');

function obsCallBack(entries) {
  const [entry] = entries;

  if (entry.isIntersecting) {
    nav.classList.remove("sticky");
  } else {
    nav.classList.add("sticky");
  }
}

const obsOptions = {
  root: null,
  threshold: 0,
  rootMargin: "-90px"
}

const observer = new IntersectionObserver(obsCallBack, obsOptions);
observer.observe(header);


// 210. Revealing Elements on Scroll

function showHideSections(entries) {
  entries.forEach(entry => {
    if (entry.isIntersecting) {
      entry.target.classList.remove("section--hidden");
    } else {
      entry.target.classList.add("section--hidden");
    }
  });
}

const obsOptionsSections = {
  root: null,
  threshold: 0,
  rootMargin: "-200px"
}

const sectionsObserver = new IntersectionObserver(showHideSections, obsOptionsSections);
const sections = document.querySelectorAll(".section");
sections.forEach(s => {
  sectionsObserver.observe(s);
  s.classList.add("section--hidden");
})

//212. Lazy Loading Images

const imgs = document.querySelectorAll("img[data-src]");
const imgsObserver = new IntersectionObserver((entries, obs) => {
  entries.forEach((entry) => {
    if (!entry.isIntersecting)
      return;
    entry.target.setAttribute("src", entry.target.dataset.src);
    
    entry.target.addEventListener('load', (e) => {
      if (e.target.dataset.src === entry.target.getAttribute("src"))
        e.target.classList.remove("lazy-img");
    })
    obs.unobserve(entry.target);
  })
}, 
{
  root: null, 
  threshold: 0.3,
});

imgs.forEach((img) => {
  imgsObserver.observe(img);
});

///////////////////////////////////////
///////////////////////////////////////
///////////////////////////////////////

// const message = document.createElement('div');

// 198. Selecting, Creating, and Deleting Elements

//Selecting elements
/*
console.log(document.documentElement);
console.log(document.body);
console.log(document.head);

const header = document.querySelector('.header');
const sections = document.querySelectorAll('.section');
console.log(sections);

document.getElementById("section--1");
const allBtns = document.getElementsByTagName("button");
console.log(allBtns);

console.log(document.getElementsByClassName("btn btn--show-modal"));

// creating and inserting elements
// document.insertAdjacentHTML()
const nav = document.querySelector(".nav__links");
const html = 
`<li class="nav__item" style="text-align: center;">
  <a class="nav__link" href="#section--1">insert HTML Test</a>
</li>`
nav.insertAdjacentHTML('beforeend', html);

// create element

message.classList.add("cookie-message");
message.innerHTML = 'We use cookies for improved functionality and analytics. <button class=btn btn--close-cookie>Got it!</button>';



console.log(clean(message));

// header.prepend(message);
header.append(message);

//copy element to add it two times
// header.prepend(message.cloneNode(true));

// header.before(message);
header.after(message);

const btn = document.querySelector(".btn");
console.log(btn);
btn.addEventListener('click', () => {
  // message.remove()
  message.parentElement.removeChild(message);
} );
*/

// 199. Styles, Attributes and Classes
/*
message.style.backgroundColor = "#37383d";
message.style.padding = "7px";
message.style.width = "100%";

// console.log(clean(message.style));
// console.log(getComputedStyle(message).color);
// console.log(getComputedStyle(message).height);
const currHeight = Number.parseFloat(getComputedStyle(message).height);
message.style.height = currHeight + 17 + 'px';

document.documentElement.style.setProperty("--color-primary", "orangered");
document.documentElement.style.setProperty("--color-primary", "orangered");


//Attributes
const logo = document.querySelector(".nav__logo");
// console.log(logo.attributes);
// console.log(clean(logo));

// console.log(logo.getAttribute("designer"));
logo.setAttribute("company", "Bankist");


// console.log(logo.src);
// console.log(logo.getAttribute("src"));

const link = document.querySelector(".nav__link--btn");
console.log(link.href);
console.log(link.getAttribute("href"));

//data attributes
console.log(logo.dataset.versionNumber);

//Classes
// logo.classList.add();
// logo.classList.remove();
// setInterval(() => logo.classList.toggle("nav__logo"), 5000);
// logo.classList.contains();
*/

// 200. Implementing Smooth Scrolling
/*
const btnScrollTo = document.querySelector(".btn--scroll-to");
const section1 = document.querySelector("#section--1")


btnScrollTo.addEventListener("click", (e) => {
  const s1Coordinate = section1.getBoundingClientRect();

  // window.scroll(0, window.pageYOffset + s1Coordinate.y)
  // window.scrollTo(0, window.pageYOffset + s1Coordinate.top);
  // const scrollOptions = {
  //   left: window.pageXOffset + s1Coordinate.x,
  //   top: window.pageYOffset + s1Coordinate.y,
  //   behavior: "smooth"
  // }
  // window.scrollTo(scrollOptions);

  section1.scrollIntoView({behavior: "smooth"});
  
  // setInterval(() => {
  //   console.clear(); 
  //   console.log("s1 Coordinate", section1.getBoundingClientRect());
  //   console.log("btnScrollTo Coordinate", e.target.getBoundingClientRect());
  //   console.log(`Current x: ${window.pageXOffset}, y: ${window.pageYOffset}`);
  //   console.log(`Height: ${document.documentElement.clientHeight}`);
  //   console.log(`Width: ${document.documentElement.clientWidth}`);

  // }, 500);
});

//201. Types of Events and Event Handlers
const h1 = document.querySelector("h1");
let i = 0;
h1.addEventListener("mouseenter", (e) => {
  console.log(`Hello ${++i}`);
  h1.addEventListener("click", h1Click)
})

// h1.onclick = () => console.log(`test on events for the first time ${++i}`);

function h1Click() {
  console.log(`hey ${++i}`);
  h1.removeEventListener('click', h1Click);
  console.log(this);
}
*/
// 203. Event Propagation in Practice

//rgb(255, 255, 255 )
/*
const randomNumInRange = (min, max) => Math.floor(Math.random() * (max - min + 1) + min);
const randomColor = () => `rgb(${randomNumInRange(0, 255)}, ${randomNumInRange(0, 255)}, ${randomNumInRange(0, 255)})`;
// console.log(randomColor());

let n = 0;
document.querySelector(".nav__link").addEventListener('click', (e) =>  {
  e.currentTarget.style.backgroundColor = randomColor();
  console.log("child", e.target, e.currentTarget, n++);
  // e.stopPropagation();
})

document.querySelector(".nav__links").addEventListener('click', (e) => {
  e.currentTarget.style.backgroundColor = randomColor();
  console.log("container", e.target, e.currentTarget, n++);
})

document.querySelector(".nav").addEventListener('click', (e) => {
  e.currentTarget.style.backgroundColor = randomColor();
  console.log("parent", e.target, e.currentTarget, n++);
}, true)
*/


// 205. DOM Traversing
/*
const h1 = document.querySelector("h1");

// Going downwards: child
console.log(h1.querySelectorAll(".highlight"));
console.log(h1.childNodes);
console.log(h1.children);
h1.firstElementChild.style.color = "white";
h1.lastElementChild.style.color = "#aaa"


// Going upwards: parents
console.log(h1.parentElement);
console.log(h1.parentNode);

h1.closest(".header").style.background = "var(--gradient-secondary)";
h1.closest("h1").style.background = "var(--gradient-primary)";

// Going sideways: siblings
console.log(h1.previousElementSibling);
console.log(h1.nextElementSibling);

console.log(h1.previousSibling);
console.log(h1.nextSibling);

console.log(h1.parentElement.children);
[...h1.parentElement.children].forEach((el) => {
  if (h1 !== el) el.style.transform = "scale(0.5)" 
})
*/


//215. Lifecycle DOM Events
document.addEventListener("DOMContentLoaded", (e) => {
  console.log(e);
})

window.addEventListener("load", (e) => {
  console.log(e);
})

window.addEventListener("beforeunload", (e) => {
  e.preventDefault();
  e.returnValue = '';
})