export const API = typeof location !== 'undefined' && ['4200', '4000'].includes(location.port)
  ? 'http://localhost:5091/api'
  : '/api';
