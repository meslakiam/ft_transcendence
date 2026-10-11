// The shop's data. Don't change this file.

export type OrderStatus = 'placed' | 'baking' | 'on-the-way' | 'delivered' | 'cancelled';

export interface Order {
  number: number;
  pizza: string;
  note?: string;
}

export interface Courier {
  name: string;
  phone: string;
}

export const ORDER: Order = {
  number: 1042,
  pizza: 'Quattro Formaggi',
  note: 'Please ring twice',
};

export const ORDER_WITHOUT_NOTE: Order = {
  number: 1043,
  pizza: 'Diavola',
};

export const COURIER: Courier = {
  name: 'Yanis',
  phone: '0611 22 33 44',
};
