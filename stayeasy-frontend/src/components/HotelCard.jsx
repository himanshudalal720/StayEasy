import { Link } from 'react-router-dom'
import { FaStar, FaMapMarkerAlt, FaWifi, FaSwimmingPool, FaDumbbell } from 'react-icons/fa'
import styles from './HotelCard.module.css'

const amenityIcons = { WiFi: <FaWifi />, Pool: <FaSwimmingPool />, Gym: <FaDumbbell /> }

export default function HotelCard({ hotel }) {
  const minPrice = hotel.roomTypes?.length
    ? Math.min(...hotel.roomTypes.map(r => r.pricePerNight))
    : null

  return (
    <div className={styles.card}>
      <div className={styles.imgWrapper}>
        <img
          src={hotel.imageUrl || `https://images.unsplash.com/photo-1566073771259-6a8506099945?w=400&q=80`}
          alt={hotel.name}
          className={styles.img}
        />
        <div className={styles.stars}>
          {Array.from({ length: hotel.starRating }).map((_, i) => (
            <FaStar key={i} className={styles.star} />
          ))}
        </div>
      </div>
      <div className={styles.body}>
        <h3 className={styles.name}>{hotel.name}</h3>
        <p className={styles.location}>
          <FaMapMarkerAlt /> {hotel.city}, {hotel.country}
        </p>
        <p className={styles.desc}>{hotel.description?.slice(0, 90)}...</p>
        <div className={styles.amenities}>
          {hotel.amenities?.slice(0, 3).map(a => (
            <span key={a.amenityId} className={styles.amenity}>
              {amenityIcons[a.name] || null} {a.name}
            </span>
          ))}
        </div>
        <div className={styles.footer}>
          <div className={styles.price}>
            {minPrice ? (
              <><span className={styles.from}>from</span> <strong>₹{minPrice}</strong><span>/night</span></>
            ) : (
              <span className={styles.from}>Check availability</span>
            )}
          </div>
          <Link to={`/hotels/${hotel.hotelId}`} className={styles.btn}>View Details</Link>
        </div>
      </div>
    </div>
  )
}
