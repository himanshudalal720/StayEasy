import { useState, useEffect } from 'react'
import { bookingService } from '../services/bookingService'
import StatusBadge from '../components/StatusBadge'
import Spinner from '../components/Spinner'
import toast from 'react-hot-toast'
import { FaCalendarAlt, FaHotel, FaTimes } from 'react-icons/fa'
import styles from './MyBookings.module.css'

export default function MyBookings() {
  const [bookings, setBookings] = useState([])
  const [loading, setLoading] = useState(true)
  const [cancelling, setCancelling] = useState(null)

  useEffect(() => {
    bookingService.getMyBookings()
      .then(res => setBookings(res.data))
      .catch(() => toast.error('Failed to load bookings'))
      .finally(() => setLoading(false))
  }, [])

  const handleCancel = async (id) => {
    if (!confirm('Cancel this booking?')) return
    setCancelling(id)
    try {
      const res = await bookingService.cancelBooking(id)
      setBookings(prev => prev.map(b => b.bookingId === id ? res.data : b))
      toast.success('Booking cancelled')
    } catch (err) {
      toast.error(err.response?.data?.message || 'Failed to cancel')
    } finally {
      setCancelling(null)
    }
  }

  if (loading) return <Spinner size="lg" text="Loading bookings..." />

  return (
    <div className={styles.page}>
      <div className="container">
        <h1 className={styles.title}><FaCalendarAlt /> My Bookings</h1>

        {bookings.length === 0 ? (
          <div className={styles.empty}>
            <FaHotel className={styles.emptyIcon} />
            <p>No bookings yet. Start exploring hotels!</p>
          </div>
        ) : (
          <div className={styles.list}>
            {bookings.map(b => (
              <div key={b.bookingId} className={styles.card}>
                <div className={styles.cardHeader}>
                  <div>
                    <h3>Booking #{b.bookingId.slice(0, 8).toUpperCase()}</h3>
                    <p className={styles.date}>{new Date(b.createdAt).toLocaleDateString('en-IN', { dateStyle: 'long' })}</p>
                  </div>
                  <StatusBadge status={b.status} />
                </div>

                <div className={styles.items}>
                  {b.items?.map(item => (
                    <div key={item.bookingItemId} className={styles.item}>
                      <FaHotel className={styles.hotelIcon} />
                      <div>
                        <p className={styles.hotelName}>{item.hotelName}</p>
                        <p className={styles.roomName}>{item.roomTypeName}</p>
                        <p className={styles.dates}>
                          {new Date(item.checkIn).toLocaleDateString()} → {new Date(item.checkOut).toLocaleDateString()}
                          <span> · {item.nights} nights</span>
                        </p>
                      </div>
                      <span className={styles.itemPrice}>₹{item.totalPrice}</span>
                    </div>
                  ))}
                </div>

                <div className={styles.cardFooter}>
                  <div className={styles.payInfo}>
                    {b.payment && (
                      <span className={styles.payStatus}>
                        Payment: <StatusBadge status={b.payment.status} />
                        {b.payment.transactionId && <span className={styles.txn}> · {b.payment.transactionId}</span>}
                      </span>
                    )}
                  </div>
                  <div className={styles.footerRight}>
                    <span className={styles.total}>Total: <strong>₹{b.totalAmount}</strong></span>
                    {(b.status === 'Confirmed' || b.status === 'Pending') && (
                      <button onClick={() => handleCancel(b.bookingId)}
                        disabled={cancelling === b.bookingId} className={styles.cancelBtn}>
                        <FaTimes /> {cancelling === b.bookingId ? 'Cancelling...' : 'Cancel'}
                      </button>
                    )}
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  )
}
