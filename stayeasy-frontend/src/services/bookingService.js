import { bookingApi } from './api'

export const bookingService = {
  // Cart
  getCart:        ()       => bookingApi.get('/cart'),
  addToCart:      (data)   => bookingApi.post('/cart/items', data),
  removeFromCart: (itemId) => bookingApi.delete(`/cart/items/${itemId}`),
  clearCart:      ()       => bookingApi.delete('/cart'),

  // Bookings — Razorpay 2-step flow
  initiateCheckout: (data)   => bookingApi.post('/bookings/initiate', data),
  confirmPayment:   (data)   => bookingApi.post('/bookings/confirm-payment', data),

  getMyBookings:  ()       => bookingApi.get('/bookings/my'),
  getBookingById: (id)     => bookingApi.get(`/bookings/${id}`),
  cancelBooking:  (id)     => bookingApi.put(`/bookings/${id}/cancel`),
}
