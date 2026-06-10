import { catalogApi } from './api'

export const catalogService = {
  getHotels:        (params) => catalogApi.get('/hotels', { params }),
  getHotelById:     (id)     => catalogApi.get(`/hotels/${id}`),
  searchHotels:     (params) => catalogApi.get('/hotels/search', { params }),
  getAvailableRooms:(id, params) => catalogApi.get(`/hotels/${id}/rooms/available`, { params }),

  // Admin
  createHotel:  (data)     => catalogApi.post('/hotels', data),
  updateHotel:  (id, data) => catalogApi.put(`/hotels/${id}`, data),
  deleteHotel:  (id)       => catalogApi.delete(`/hotels/${id}`),
  addRoomType:  (data)     => catalogApi.post('/hotels/roomtypes', data),
  addAmenity:   (data)     => catalogApi.post('/hotels/amenities', data),
}
