'use strict';
// Exercise 16.23 — Our own country API: an explorer page
// Read exercise.md first. The country API must be running. Open with Live Server.

const API = 'http://localhost:5000/countries/v5';
const PAGE_SIZE = 10;

const form = document.querySelector('.search');
const selectProperty = document.querySelector('.search__property');
const inputValue = document.querySelector('.search__value');
const btnPrev = document.querySelector('.btn-prev');
const btnNext = document.querySelector('.btn-next');
const labelMeta = document.querySelector('.meta');
const message = document.querySelector('.message');
const list = document.querySelector('.results');

// TODO Task 1 — getJSON that keeps the server's message

// TODO Task 2 — render a list of countries

// TODO Task 3 — browse page by page

// TODO Task 4 — search by any property

// TODO Task 5 — test the errors
