import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { FaSearch, FaCalendarAlt, FaUsers, FaMapMarkerAlt } from 'react-icons/fa'
import styles from './Home.module.css'

export default function Home() {
  const [search, setSearch] = useState({ city: '', checkIn: '', checkOut: '', guests: 1 })
  const navigate = useNavigate()

  const handleSearch = (e) => {
    e.preventDefault()
    const params = new URLSearchParams()
    if (search.city) params.set('city', search.city)
    if (search.checkIn) params.set('checkIn', search.checkIn)
    if (search.checkOut) params.set('checkOut', search.checkOut)
    if (search.guests) params.set('guests', search.guests)
    navigate(`/hotels?${params.toString()}`)
  }

  return (
    <div className={styles.page}>
      <section className={styles.hero}>
        <div className={styles.heroContent}>
          <h1 className={styles.heroTitle}>Find Your Perfect Stay</h1>
          <p className={styles.heroSubtitle}>
            Book hotels worldwide with the best prices and instant confirmation
          </p>
          <form onSubmit={handleSearch} className={styles.searchBox}>
            <div className={styles.searchField}>
              <FaMapMarkerAlt className={styles.icon} />
              <input placeholder="City or destination" value={search.city}
                onChange={e => setSearch({ ...search, city: e.target.value })} />
            </div>
            <div className={styles.searchField}>
              <FaCalendarAlt className={styles.icon} />
              <input type="date" value={search.checkIn}
                onChange={e => setSearch({ ...search, checkIn: e.target.value })} />
            </div>
            <div className={styles.searchField}>
              <FaCalendarAlt className={styles.icon} />
              <input type="date" value={search.checkOut}
                onChange={e => setSearch({ ...search, checkOut: e.target.value })} />
            </div>
            <div className={styles.searchField}>
              <FaUsers className={styles.icon} />
              <input type="number" min="1" placeholder="Guests" value={search.guests}
                onChange={e => setSearch({ ...search, guests: e.target.value })} />
            </div>
            <button type="submit" className={styles.searchBtn}>
              <FaSearch /> Search
            </button>
          </form>
        </div>
      </section>
    </div>
  )
}
