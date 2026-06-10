import { useState, useEffect } from 'react'
import { useSearchParams } from 'react-router-dom'
import { catalogService } from '../services/catalogService'
import HotelCard from '../components/HotelCard'
import HotelsMap from '../components/HotelsMap'
import Spinner from '../components/Spinner'
import toast from 'react-hot-toast'
import { FaFilter, FaMap, FaThLarge } from 'react-icons/fa'
import styles from './Hotels.module.css'

export default function Hotels() {
  const [searchParams] = useSearchParams()
  const [hotels, setHotels] = useState([])
  const [loading, setLoading] = useState(true)
  const [view, setView] = useState('grid') // 'grid' | 'map'
  const [filters, setFilters] = useState({
    city: searchParams.get('city') || '',
    minStars: searchParams.get('minStars') || '',
  })

  useEffect(() => { fetchHotels() }, [])

  const fetchHotels = async () => {
    setLoading(true)
    try {
      const res = await catalogService.getHotels()
      setHotels(res.data)
    } catch (err) {
      toast.error('Failed to load hotels')
    } finally {
      setLoading(false)
    }
  }

  const applyFilters = () => {
    return hotels.filter(h => {
      if (filters.city && !h.city.toLowerCase().includes(filters.city.toLowerCase())) return false
      if (filters.minStars && h.starRating < parseInt(filters.minStars)) return false
      return true
    })
  }

  const filtered = applyFilters()

  if (loading) return <Spinner size="lg" text="Loading hotels..." />

  return (
    <div className={styles.page}>
      <div className="container">
        <div className={styles.header}>
          <div>
            <h1 className={styles.title}>Explore Hotels</h1>
            <p className={styles.subtitle}>{filtered.length} luxury hotels across India</p>
          </div>
          <div className={styles.viewToggle}>
            <button onClick={() => setView('grid')} className={`${styles.viewBtn} ${view === 'grid' ? styles.activeView : ''}`}>
              <FaThLarge /> Grid
            </button>
            <button onClick={() => setView('map')} className={`${styles.viewBtn} ${view === 'map' ? styles.activeView : ''}`}>
              <FaMap /> Map
            </button>
          </div>
        </div>

        <div className={styles.filters}>
          <FaFilter className={styles.filterIcon} />
          <input
            placeholder="Filter by city..."
            value={filters.city}
            onChange={e => setFilters({ ...filters, city: e.target.value })}
            className={styles.filterInput}
          />
          <select
            value={filters.minStars}
            onChange={e => setFilters({ ...filters, minStars: e.target.value })}
            className={styles.filterInput}
          >
            <option value="">All Ratings</option>
            <option value="3">3+ Stars</option>
            <option value="4">4+ Stars</option>
            <option value="5">5 Stars</option>
          </select>
        </div>

        {view === 'map' ? (
          <HotelsMap hotels={filtered} />
        ) : (
          <>
            <div className={styles.grid}>
              {filtered.map(hotel => <HotelCard key={hotel.hotelId} hotel={hotel} />)}
            </div>
            {filtered.length === 0 && (
              <div className={styles.empty}>No hotels match your filters.</div>
            )}
          </>
        )}
      </div>
    </div>
  )
}
