// The cart's data. Don't change this file.

export interface CartLine {
  id: string;
  name: string;
  emoji: string;
  price: number; // € for one
  quantity: number;
}

export const CART: CartLine[] = [
  { id: 'p1', name: 'Baguette', emoji: '🥖', price: 1.2, quantity: 2 },
  { id: 'p2', name: 'Goat cheese', emoji: '🧀', price: 4.5, quantity: 1 },
  { id: 'p3', name: 'Apples', emoji: '🍎', price: 0.6, quantity: 5 },
  { id: 'p4', name: 'Milk', emoji: '🥛', price: 0.95, quantity: 2 },
];
