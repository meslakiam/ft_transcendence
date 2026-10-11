// The ticket shop's data. Don't change this file.

export interface Concert {
  id: string;
  band: string;
  city: string;
  date: string; // the day of the concert, like '2026-11-14'
  doorsOpen: string; // the day and time, like '2026-11-14T19:30'
}

export const CONCERTS: Concert[] = [
  { id: 'c1', band: 'Blue Harbor', city: 'Lisbon', date: '2026-11-14', doorsOpen: '2026-11-14T19:30' },
  { id: 'c2', band: 'Mira Sol', city: 'Casablanca', date: '2026-12-05', doorsOpen: '2026-12-05T20:00' },
  { id: 'c3', band: 'Nova Choir', city: 'Oslo', date: '2027-01-23', doorsOpen: '2027-01-23T18:45' },
];

// a Date object: October 20, 2026, at 10:00 (months start at 0 in JavaScript)
export const NEXT_SALE = new Date(2026, 9, 20, 10, 0);
