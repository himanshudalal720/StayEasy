import { identityApi } from './api'

export const authService = {
  signup:      (data) => identityApi.post('/auth/signup', data),
  login:       (data) => identityApi.post('/auth/login', data),
  verifyOtp:   (data) => identityApi.post('/auth/verify-otp', data),
  resendOtp:   (data) => identityApi.post('/auth/resend-otp', data),
  logout:      (data) => identityApi.post('/auth/logout', data),
  refresh:     (data) => identityApi.post('/auth/refresh', data),
  getProfile:  ()     => identityApi.get('/users/profile'),
  updateProfile: (data) => identityApi.put('/users/profile', data),
}
