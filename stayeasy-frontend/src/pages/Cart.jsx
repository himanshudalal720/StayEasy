import { useCart } from '../context/CartContext'
import { useNavigate } from 'react-router-dom'
import Spinner from '../components/Spinner'
import toast from 'react-hot-toast'
import { FaTrash, FaShoppingCart, FaArrowRight } from 'react-icons/fa'
import styles from './Cart.module.css'

export default function Cart() {
  const { cart, loading, removeFromCart } = useCart()
  const navigate = useNavigate()

  const handleRemove = async (itemId) => {
    try { await removeFromCart(itemId); toast.success('Item removed') }
    catch { toast.error('Failed to remove item') }
  }

  if (loading) return <Spinner size="lg" text="Loading cart..." />

  const items = cart?.items || []
  const total = items.reduce((sum, i) => sum + (i.totalPrice || i.pricePerNight * i.nights), 0)

  return (
    <div className={styles.page}>
      <div className="container">
        <h1 className={styles.title}><FaShoppingCart /> Your Cart</h1>

        {items.length === 0 ? (
          <div className={styles.empty}>
            <FaShoppingCart className={styles.emptyIcon} />
            <p>Your cart is empty</p>
            <button onClick={() => navigate('/hotels')} className={styles.browseBtn}>Browse Hotels</button>
          </div>
        ) : (
          <div className={styles.layout}>
            <div className={styles.items}>
              {items.map(item => (
                <div key={item.cartItemId} className={styles.item}>
                  <div className={styles.itemInfo}>
                    <h3>{item.hotelName}</h3>
                    <p className={styles.roomName}>{item.roomTypeName}</p>
                    <div className={styles.dates}>
                      <span>Check-in: <strong>{new Date(item.checkIn).toLocaleDateString()}</strong></span>
                      <span>Check-out: <strong>{new Date(item.checkOut).toLocaleDateString()}</strong></span>
                      <span>Nights: <strong>{item.nights}</strong></span>
                    </div>
                  </div>
                  <div className={styles.itemRight}>
                    <span className={styles.price}>₹{item.totalPrice || item.pricePerNight * item.nights}</span>
                    <button onClick={() => handleRemove(item.cartItemId)} className={styles.removeBtn}>
                      <FaTrash />
                    </button>
                  </div>
                </div>
              ))}
            </div>

            <div className={styles.summary}>
              <h2>Order Summary</h2>
              {items.map(item => (
                <div key={item.cartItemId} className={styles.summaryRow}>
                  <span>{item.roomTypeName}</span>
                  <span>₹{item.totalPrice || item.pricePerNight * item.nights}</span>
                </div>
              ))}
              <div className={styles.divider} />
              <div className={styles.totalRow}>
                <strong>Total</strong>
                <strong className={styles.totalAmount}>₹{total}</strong>
              </div>
              <button onClick={() => navigate('/checkout')} className={styles.checkoutBtn}>
                Proceed to Checkout <FaArrowRight />
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  )
}
