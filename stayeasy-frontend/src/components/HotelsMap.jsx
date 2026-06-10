import { useEffect, useRef } from 'react'
import L from 'leaflet'
import 'leaflet/dist/leaflet.css'
import styles from './HotelMap.module.css'
import { useNavigate } from 'react-router-dom'

delete L.Icon.Default.prototype._getIconUrl
L.Icon.Default.mergeOptions({
  iconRetinaUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png',
  iconUrl:       'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png',
  shadowUrl:     'https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png',
})

export default function HotelsMap({ hotels }) {
  const mapRef      = useRef(null)
  const mapInstance = useRef(null)
  const navigate    = useNavigate()

  useEffect(() => {
    if (!mapRef.current || mapInstance.current || !hotels?.length) return

    const map = L.map(mapRef.current, {
      center: [20.5937, 78.9629], // India center
      zoom: 5,
    })

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors',
      maxZoom: 19,
    }).addTo(map)

    hotels.forEach(hotel => {
      if (!hotel.latitude || !hotel.longitude) return

      const minPrice = hotel.roomTypes?.length
        ? Math.min(...hotel.roomTypes.map(r => r.pricePerNight))
        : null

      const icon = L.divIcon({
        html: `<div style="background:#1a237e;color:white;padding:5px 9px;border-radius:8px;font-size:11px;font-weight:700;white-space:nowrap;box-shadow:0 2px 8px rgba(0,0,0,0.25);cursor:pointer">
          🏨 ${hotel.name.split(' ').slice(0,3).join(' ')}
          ${minPrice ? `<br><span style="color:#ffa040">₹${minPrice}/night</span>` : ''}
        </div>`,
        className: '',
      })

      L.marker([hotel.latitude, hotel.longitude], { icon })
        .addTo(map)
        .bindPopup(`
          <div style="min-width:180px">
            <b style="font-size:14px">${hotel.name}</b><br>
            <span style="color:#64748b;font-size:12px">${hotel.city}, ${hotel.state}</span><br>
            ${'⭐'.repeat(hotel.starRating)}<br>
            ${minPrice ? `<span style="color:#1a237e;font-weight:700;font-size:14px">₹${minPrice}/night</span>` : ''}
            <br><a href="/hotels/${hotel.hotelId}" style="color:#1a237e;font-weight:600;font-size:12px">View Details →</a>
          </div>
        `)
    })

    mapInstance.current = map
    return () => { map.remove(); mapInstance.current = null }
  }, [hotels])

  return (
    <div className={styles.wrapper}>
      <div ref={mapRef} style={{ height: '400px', width: '100%' }} />
    </div>
  )
}
