import type { OrderStatus } from './types.js';

// Dozwolone zmiany statusu zamówienia (te same reguły egzekwuje API).
const transitions: Record<OrderStatus, OrderStatus[]> = {
	New: ['Paid', 'Cancelled'],
	Paid: ['Shipped', 'Cancelled'],
	Shipped: ['Completed', 'Cancelled'],
	Completed: [],
	Cancelled: []
};

export const nextStatuses = (status: OrderStatus): OrderStatus[] => transitions[status];

export const orderStatuses: OrderStatus[] = ['New', 'Paid', 'Shipped', 'Completed', 'Cancelled'];
