import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { catalogService } from '../services/catalogService'
import { useCart } from '../context/CartContext'
import { useAuth } from '../context/AuthContext'
import HotelMap from '../components/HotelMap'
import Spinner from '../components/Spinner'
import toast from 'react-hot-toast'
import { FaStar, FaMapMarkerAlt, FaWifi, FaSwimmingPool, FaDumbbell, FaParking } from 'react-icons/fa'
import styles from './HotelDetail.module.css'

const amenityIcons = { WiFi: <FaWifi />, Pool: <FaSwimmingPool />, Gym: <FaDumbbell />, Parking: <FaParking /> }

export default function HotelDetail() {
  const { id } = useParams()
  const [hotel, setHotel] = useState(null)
  const [loading, setLoading] = useState(true)
  const [checkIn, setCheckIn] = useState('')
  const [checkOut, setCheckOut] = useState('')
  const [addingId, setAddingId] = useState(null)
  const { addToCart } = useCart()
  const { user } = useAuth()
  const navigate = useNavigate()

  useEffect(() => {
    catalogService.getHotelById(id)
      .then(res => setHotel(res.data))
      .catch(() => toast.error('Hotel not found'))
      .finally(() => setLoading(false))
  }, [id])

  const handleAddToCart = async (room) => {
    if (!user) { toast.error('Please login to book'); return navigate('/login') }
    if (!checkIn || !checkOut) return toast.error('Please select check-in and check-out dates')
    if (new Date(checkOut) <= new Date(checkIn)) return toast.error('Check-out must be after check-in')
    setAddingId(room.roomTypeId)
    try {
      await addToCart({
        hotelId: hotel.hotelId,
        roomTypeId: room.roomTypeId,
        hotelName: hotel.name,
        roomTypeName: room.name,
        checkIn:  new Date(checkIn + 'T00:00:00').toISOString(),
        checkOut: new Date(checkOut + 'T00:00:00').toISOString(),
        guests: 1,
        pricePerNight: room.pricePerNight,
      })
      toast.success(`${room.name} added to cart!`)
    } catch (err) {
      toast.error(err.response?.data?.message || 'Failed to add to cart')
    } finally {
      setAddingId(null)
    }
  }

  if (loading) return <Spinner size="lg" text="Loading hotel..." />
  if (!hotel) return <div className={styles.error}>Hotel not found</div>

  return (
    <div className={styles.page}>
      <div className="container">
        <div className={styles.hero}>
          <img src={hotel.imageUrl || `https://images.unsplash.com/photo-1566073771259-6a8506099945?w=1200&q=80`} alt={hotel.name} className={styles.heroImg} />
          <div className={styles.heroOverlay}>
            <div className={styles.stars}>
              {Array.from({ length: hotel.starRating }).map((_, i) => <FaStar key={i} />)}
            </div>
            <h1 className={styles.name}>{hotel.name}</h1>
            <p className={styles.location}><FaMapMarkerAlt /> {hotel.address}, {hotel.city}, {hotel.country}</p>
          </div>
        </div>

        <div className={styles.content}>
          <div className={styles.main}>
            <section className={styles.section}>
              <h2>About</h2>
              <p>{hotel.description}</p>
            </section>

            <section className={styles.section}>
              <h2>Location & Navigation</h2>
              <p className={styles.locationText}>
                <FaMapMarkerAlt style={{ color: 'var(--primary)' }} />
                {hotel.address}, {hotel.city}, {hotel.state}, {hotel.country}
                {hotel.latitude && <span style={{ color: 'var(--gray-400)', fontSize: '12px', marginLeft: '8px' }}>
                  ({hotel.latitude.toFixed(4)}, {hotel.longitude.toFixed(4)})
                </span>}
              </p>
              {hotel.latitude && hotel.longitude && (
                <HotelMap hotel={hotel} />
              )}
            </section>

            {hotel.amenities?.length > 0 && (
              <section className={styles.section}>
                <h2>Amenities</h2>
                <div className={styles.amenities}>
                  {hotel.amenities.map(a => (
                    <span key={a.amenityId} className={styles.amenity}>
                      {amenityIcons[a.name] || null} {a.name}
                    </span>
                  ))}
                </div>
              </section>
            )}

            <section className={styles.section}>
              <h2>Available Rooms</h2>
              <div className={styles.dateRow}>
                <div className={styles.dateField}>
                  <label>Check-in</label>
                  <input type="date" value={checkIn} min={new Date().toISOString().split('T')[0]}
                    onChange={e => setCheckIn(e.target.value)} className={styles.dateInput} />
                </div>
                <div className={styles.dateField}>
                  <label>Check-out</label>
                  <input type="date" value={checkOut} min={checkIn || new Date().toISOString().split('T')[0]}
                    onChange={e => setCheckOut(e.target.value)} className={styles.dateInput} />
                </div>
              </div>
              <div className={styles.rooms}>
                {hotel.roomTypes?.map(room => (
                  <div key={room.roomTypeId} className={styles.roomCard}>
                    <div className={styles.roomInfo}>
                      <h3>{room.name}</h3>
                      <p>{room.description}</p>
                      <p className={styles.roomMeta}>Max {room.maxOccupancy} guests · {room.totalRooms} rooms</p>
                    </div>
                    <div className={styles.roomPrice}>
                      <span className={styles.price}>₹{room.pricePerNight}<small>/night</small></span>
                      <button
                        onClick={() => handleAddToCart(room)}
                        disabled={addingId === room.roomTypeId || !room.isAvailable}
                        className={styles.addBtn}
                      >
                        {addingId === room.roomTypeId ? 'Adding...' : room.isAvailable ? 'Add to Cart' : 'Unavailable'}
                      </button>
                    </div>
                  </div>
                ))}
              </div>
            </section>
          </div>
        </div>
      </div>
    </div>
  )
}
