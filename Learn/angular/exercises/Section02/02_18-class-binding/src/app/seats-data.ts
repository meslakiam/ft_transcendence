// The cinema's data. Don't change this file.

export interface Seat {
  id: string;
  taken: boolean;
  selected: boolean;
}

export const TICKET_PRICE = 9; // €
export const MAX_SEATS = 4; // per order

export const SEATS: Seat[] = [
  { id: 'A1', taken: false, selected: false },
  { id: 'A2', taken: false, selected: false },
  { id: 'A3', taken: true, selected: false },
  { id: 'A4', taken: true, selected: false },
  { id: 'A5', taken: false, selected: false },
  { id: 'A6', taken: false, selected: false },
  { id: 'B1', taken: true, selected: false },
  { id: 'B2', taken: false, selected: false },
  { id: 'B3', taken: false, selected: false },
  { id: 'B4', taken: false, selected: false },
  { id: 'B5', taken: false, selected: false },
  { id: 'B6', taken: false, selected: false },
];
