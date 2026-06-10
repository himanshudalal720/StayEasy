import { adminApi } from './api'

export const adminService = {
  getUsers:            ()        => adminApi.get('/admin/users'),
  updateUserStatus:    (id, data) => adminApi.put(`/admin/users/${id}/status`, data),
  getBookings:         ()        => adminApi.get('/admin/bookings'),
  updateBookingStatus: (id, data) => adminApi.put(`/admin/bookings/${id}/status`, data),
  getRevenueReport:    ()        => adminApi.get('/admin/reports/revenue'),
}
