import { useEffect, useRef, useState } from 'react'
import L from 'leaflet'
import 'leaflet/dist/leaflet.css'
import styles from './HotelMap.module.css'
import { FaRoute, FaLocationArrow, FaTimes } from 'react-icons/fa'
import toast from 'react-hot-toast'

// Fix Leaflet default marker icon (broken in Vite)
delete L.Icon.Default.prototype._getIconUrl
L.Icon.Default.mergeOptions({
  iconRetinaUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png',
  iconUrl:       'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png',
  shadowUrl:     'https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png',
})

const GRAPHHOPPER_KEY = 'a6d579ef-76d0-4a0e-abd5-b8c8e81c8506'

export default function HotelMap({ hotel, allHotels = [] }) {
  const mapRef      = useRef(null)
  const mapInstance = useRef(null)
  const routeLayer  = useRef(null)
  const [userPos, setUserPos]       = useState(null)
  const [routing, setRouting]       = useState(false)
  const [routeInfo, setRouteInfo]   = useState(null)
  const [showAllHotels, setShowAllHotels] = useState(false)

  useEffect(() => {
    if (!mapRef.current || mapInstance.current) return

    // Init map centered on hotel
    const map = L.map(mapRef.current, {
      center: [hotel.latitude, hotel.longitude],
      zoom: 14,
      zoomControl: true,
    })

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
      maxZoom: 19,
    }).addTo(map)

    // Hotel marker (red)
    const hotelIcon = L.divIcon({
      html: `<div style="background:#1a237e;color:white;padding:6px 10px;border-radius:8px;font-size:12px;font-weight:700;white-space:nowrap;box-shadow:0 2px 8px rgba(0,0,0,0.3)">🏨 ${hotel.name}</div>`,
      className: '',
      iconAnchor: [0, 0],
    })
    L.marker([hotel.latitude, hotel.longitude], { icon: hotelIcon })
      .addTo(map)
      .bindPopup(`<b>${hotel.name}</b><br>${hotel.city}, ${hotel.state}`)
      .openPopup()

    mapInstance.current = map
    return () => { map.remove(); mapInstance.current = null }
  }, [hotel])

  // Toggle all hotels on map
  useEffect(() => {
    if (!mapInstance.current) return
    const map = mapInstance.current

    // Remove existing hotel markers (except main)
    map.eachLayer(layer => {
      if (layer._isOtherHotel) map.removeLayer(layer)
    })

    if (showAllHotels && allHotels.length > 0) {
      allHotels.forEach(h => {
        if (h.hotelId === hotel.hotelId) return
        const icon = L.divIcon({
          html: `<div style="background:#ff6f00;color:white;padding:4px 8px;border-radius:6px;font-size:11px;font-weight:600;white-space:nowrap;box-shadow:0 2px 6px rgba(0,0,0,0.2)">🏨 ${h.name}</div>`,
          className: '',
        })
        const m = L.marker([h.latitude, h.longitude], { icon })
          .addTo(map)
          .bindPopup(`<b>${h.name}</b><br>${h.city}, ${h.state}`)
        m._isOtherHotel = true
      })
    }
  }, [showAllHotels, allHotels])

  const getUserLocation = () => {
    if (!navigator.geolocation) return toast.error('Geolocation not supported')
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        const { latitude, longitude } = pos.coords
        setUserPos({ lat: latitude, lng: longitude })

        const map = mapInstance.current
        if (!map) return

        // Remove old user marker
        map.eachLayer(l => { if (l._isUserMarker) map.removeLayer(l) })

        const userIcon = L.divIcon({
          html: `<div style="background:#16a34a;color:white;padding:6px 10px;border-radius:8px;font-size:12px;font-weight:700;box-shadow:0 2px 8px rgba(0,0,0,0.3)">📍 You</div>`,
          className: '',
        })
        const m = L.marker([latitude, longitude], { icon: userIcon })
          .addTo(map)
          .bindPopup('Your Location')
        m._isUserMarker = true

        map.fitBounds([
          [latitude, longitude],
          [hotel.latitude, hotel.longitude]
        ], { padding: [40, 40] })

        toast.success('Location found! Click "Get Route" to navigate.')
      },
      () => toast.error('Could not get your location')
    )
  }

  const getRoute = async () => {
    if (!userPos) return toast.error('First click "My Location"')
    setRouting(true)
    setRouteInfo(null)

    try {
      const url = `https://graphhopper.com/api/1/route?point=${userPos.lat},${userPos.lng}&point=${hotel.latitude},${hotel.longitude}&vehicle=car&locale=en&calc_points=true&key=${GRAPHHOPPER_KEY}`
      const res  = await fetch(url)
      const data = await res.json()

      if (data.message) throw new Error(data.message)

      const path   = data.paths[0]
      const points = decodePolyline(path.points)
      const distKm = (path.distance / 1000).toFixed(1)
      const mins   = Math.round(path.time / 60000)

      setRouteInfo({ distKm, mins })

      const map = mapInstance.current
      if (!map) return

      // Remove old route
      if (routeLayer.current) map.removeLayer(routeLayer.current)

      routeLayer.current = L.polyline(points, {
        color: '#1a237e', weight: 5, opacity: 0.8,
        dashArray: null,
      }).addTo(map)

      map.fitBounds(routeLayer.current.getBounds(), { padding: [40, 40] })
    } catch (err) {
      // Fallback: draw straight line if API key not set
      if (GRAPHHOPPER_KEY === 'YOUR_GRAPHHOPPER_API_KEY') {
        const map = mapInstance.current
        if (routeLayer.current) map.removeLayer(routeLayer.current)
        routeLayer.current = L.polyline(
          [[userPos.lat, userPos.lng], [hotel.latitude, hotel.longitude]],
          { color: '#1a237e', weight: 4, opacity: 0.7, dashArray: '8,6' }
        ).addTo(map)
        map.fitBounds(routeLayer.current.getBounds(), { padding: [40, 40] })

        const dist = getDistanceKm(userPos.lat, userPos.lng, hotel.latitude, hotel.longitude)
        setRouteInfo({ distKm: dist.toFixed(1), mins: Math.round(dist * 2), straight: true })
        toast('Showing straight-line distance. Add GraphHopper API key for real routing.', { icon: 'ℹ️' })
      } else {
        toast.error('Route failed: ' + err.message)
      }
    } finally {
      setRouting(false)
    }
  }

  const clearRoute = () => {
    if (routeLayer.current && mapInstance.current) {
      mapInstance.current.removeLayer(routeLayer.current)
      routeLayer.current = null
    }
    setRouteInfo(null)
  }

  return (
    <div className={styles.wrapper}>
      <div className={styles.toolbar}>
        <button onClick={getUserLocation} className={styles.btn}>
          <FaLocationArrow /> My Location
        </button>
        <button onClick={getRoute} disabled={routing || !userPos} className={`${styles.btn} ${styles.routeBtn}`}>
          <FaRoute /> {routing ? 'Getting Route...' : 'Get Route'}
        </button>
        <button
          onClick={() => setShowAllHotels(p => !p)}
          className={`${styles.btn} ${showAllHotels ? styles.activeBtn : ''}`}
        >
          🏨 {showAllHotels ? 'Hide' : 'Show'} All Hotels
        </button>
        {routeInfo && (
          <div className={styles.routeInfo}>
            <span>📍 {routeInfo.distKm} km</span>
            <span>⏱ ~{routeInfo.mins} min{routeInfo.straight ? ' (straight line)' : ''}</span>
            <button onClick={clearRoute} className={styles.clearBtn}><FaTimes /></button>
          </div>
        )}
      </div>
      <div ref={mapRef} className={styles.map} />
    </div>
  )
}

// Decode Google-encoded polyline (GraphHopper uses this format)
function decodePolyline(encoded) {
  const points = []
  let index = 0, lat = 0, lng = 0
  while (index < encoded.length) {
    let b, shift = 0, result = 0
    do { b = encoded.charCodeAt(index++) - 63; result |= (b & 0x1f) << shift; shift += 5 } while (b >= 0x20)
    lat += (result & 1) ? ~(result >> 1) : result >> 1
    shift = 0; result = 0
    do { b = encoded.charCodeAt(index++) - 63; result |= (b & 0x1f) << shift; shift += 5 } while (b >= 0x20)
    lng += (result & 1) ? ~(result >> 1) : result >> 1
    points.push([lat / 1e5, lng / 1e5])
  }
  return points
}

// Haversine straight-line distance
function getDistanceKm(lat1, lon1, lat2, lon2) {
  const R = 6371
  const dLat = (lat2 - lat1) * Math.PI / 180
  const dLon = (lon2 - lon1) * Math.PI / 180
  const a = Math.sin(dLat/2)**2 + Math.cos(lat1*Math.PI/180) * Math.cos(lat2*Math.PI/180) * Math.sin(dLon/2)**2
  return R * 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1-a))
}
