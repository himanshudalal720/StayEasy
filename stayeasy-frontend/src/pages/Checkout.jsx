import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { bookingService } from '../services/bookingService'
import { useCart } from '../context/CartContext'
import { useAuth } from '../context/AuthContext'
import toast from 'react-hot-toast'
import { FaUser, FaCreditCard, FaCheckCircle, FaTimesCircle } from 'react-icons/fa'
import styles from './Checkout.module.css'

const STEPS = ['Guest Details', 'Payment', 'Confirm']

// Load Razorpay script dynamically
function loadRazorpayScript() {
  return new Promise((resolve) => {
    if (document.getElementById('razorpay-script')) return resolve(true)
    const script = document.createElement('script')
    script.id  = 'razorpay-script'
    script.src = 'https://checkout.razorpay.com/v1/checkout.js'
    script.onload  = () => resolve(true)
    script.onerror = () => resolve(false)
    document.body.appendChild(script)
  })
}

export default function Checkout() {
  const [step, setStep]       = useState(0)
  const [guest, setGuest]     = useState({ firstName: '', lastName: '', email: '', phoneNumber: '', specialRequests: '' })
  const [loading, setLoading] = useState(false)
  const [booking, setBooking] = useState(null)
  const { cart, refreshCart } = useCart()
  const { user } = useAuth()
  const navigate = useNavigate()

  const items = cart?.items || []
  const total = items.reduce((sum, i) => sum + (i.totalPrice || i.pricePerNight * i.nights), 0)

  const handleGuestNext = () => {
    if (!guest.firstName || !guest.email || !guest.phoneNumber)
      return toast.error('Please fill First Name, Email and Phone')
    setStep(1)
  }

  const handlePay = async () => {
    setLoading(true)
    try {
      // Step 1 — Create booking + Razorpay order
      const res   = await bookingService.initiateCheckout({ guestDetails: guest, paymentMethod: 'Razorpay' })
      const order = res.data  // { razorpayOrderId, amount, currency, keyId, bookingId }

      // Load Razorpay checkout script
      const loaded = await loadRazorpayScript()
      if (!loaded) {
        toast.error('Failed to load Razorpay. Check your internet connection.')
        setLoading(false)
        return
      }

      // Open Razorpay modal
      const options = {
        key:      order.keyId,
        amount:   order.amount * 100,   // paise
        currency: order.currency,
        name:     'StayEasy Hotel Booking',
        description: `Booking #${order.bookingId.slice(0, 8).toUpperCase()}`,
        image:    '/vite.svg',
        order_id: order.razorpayOrderId,
        prefill: {
          name:    `${guest.firstName} ${guest.lastName}`,
          email:   guest.email,
          contact: guest.phoneNumber,
        },
        theme: { color: '#1a237e' },

        handler: async (response) => {
          // Step 2 — Verify payment with backend
          try {
            const verifyRes = await bookingService.confirmPayment({
              bookingId:          order.bookingId,
              razorpayOrderId:    response.razorpay_order_id,
              razorpayPaymentId:  response.razorpay_payment_id,
              razorpaySignature:  response.razorpay_signature,
            })
            setBooking(verifyRes.data)
            setStep(2)
            refreshCart()
            toast.success(verifyRes.data.status === 'Confirmed'
              ? '🎉 Booking Confirmed!'
              : 'Payment failed. Please try again.')
          } catch (err) {
            toast.error(err.response?.data?.message || 'Payment verification failed')
          }
        },

        modal: {
          ondismiss: () => {
            toast('Payment cancelled. Your booking is saved as Pending.', { icon: 'ℹ️' })
            setLoading(false)
          }
        }
      }

      const rzp = new window.Razorpay(options)
      rzp.on('payment.failed', (response) => {
        toast.error(`Payment failed: ${response.error.description}`)
        setLoading(false)
      })
      rzp.open()

    } catch (err) {
      toast.error(err.response?.data?.message || 'Checkout failed. Please try again.')
      setLoading(false)
    }
  }

  return (
    <div className={styles.page}>
      <div className="container">
        <h1 className={styles.title}>Checkout</h1>

        {/* Stepper */}
        <div className={styles.stepper}>
          {STEPS.map((s, i) => (
            <div key={s} className={`${styles.step} ${i <= step ? styles.active : ''} ${i < step ? styles.done : ''}`}>
              <div className={styles.stepCircle}>{i < step ? '✓' : i + 1}</div>
              <span>{s}</span>
              {i < STEPS.length - 1 && <div className={`${styles.stepLine} ${i < step ? styles.lineDone : ''}`} />}
            </div>
          ))}
        </div>

        <div className={styles.layout}>
          <div className={styles.main}>

            {/* Step 0 — Guest Details */}
            {step === 0 && (
              <div className={styles.card}>
                <h2><FaUser /> Guest Details</h2>
                <div className={styles.formGrid}>
                  {[['firstName','First Name *'],['lastName','Last Name'],['email','Email *'],['phoneNumber','Phone *']].map(([k,l]) => (
                    <div key={k} className={styles.field}>
                      <label>{l}</label>
                      <input value={guest[k]} onChange={e => setGuest({...guest,[k]:e.target.value})}
                        placeholder={l.replace(' *','')} className={styles.input} />
                    </div>
                  ))}
                  <div className={styles.field} style={{gridColumn:'1/-1'}}>
                    <label>Special Requests</label>
                    <textarea value={guest.specialRequests}
                      onChange={e => setGuest({...guest,specialRequests:e.target.value})}
                      placeholder="Any special requests..." className={styles.input} rows={3} />
                  </div>
                </div>
                <button onClick={handleGuestNext} className={styles.nextBtn}>
                  Continue to Payment
                </button>
              </div>
            )}

            {/* Step 1 — Payment */}
            {step === 1 && (
              <div className={styles.card}>
                <h2><FaCreditCard /> Secure Payment via Razorpay</h2>

                <div className={styles.razorpayInfo}>
                  <img src="https://razorpay.com/favicon.ico" alt="Razorpay" width={20} />
                  <span>Powered by <strong>Razorpay</strong> — India's most trusted payment gateway</span>
                </div>

                <div className={styles.paymentMethods}>
                  <div className={styles.payMethod}><span>💳</span> Credit / Debit Card</div>
                  <div className={styles.payMethod}><span>📱</span> UPI (GPay, PhonePe, Paytm)</div>
                  <div className={styles.payMethod}><span>🏦</span> Net Banking</div>
                  <div className={styles.payMethod}><span>💰</span> Wallets</div>
                </div>

                <p className={styles.secureNote}>
                  🔒 Your payment is secured with 256-bit SSL encryption
                </p>

                <div className={styles.btnRow}>
                  <button onClick={() => setStep(0)} className={styles.backBtn}>Back</button>
                  <button onClick={handlePay} disabled={loading} className={styles.nextBtn}>
                    {loading ? 'Opening Payment...' : `Pay ₹${total.toLocaleString('en-IN')}`}
                  </button>
                </div>
              </div>
            )}

            {/* Step 2 — Confirmation */}
            {step === 2 && booking && (
              <div className={styles.card}>
                <div className={styles.confirmHeader}>
                  {booking.status === 'Confirmed'
                    ? <FaCheckCircle className={styles.successIcon} />
                    : <FaTimesCircle className={styles.failIcon} />}
                  <h2>{booking.status === 'Confirmed' ? '🎉 Booking Confirmed!' : 'Payment Failed'}</h2>
                  <p className={styles.bookingId}>
                    Booking ID: <strong>{booking.bookingId.slice(0,8).toUpperCase()}</strong>
                  </p>
                </div>

                <div className={styles.confirmDetails}>
                  <div className={styles.detailRow}><span>Status</span>
                    <strong style={{color: booking.status==='Confirmed' ? '#16a34a' : '#dc2626'}}>
                      {booking.status}
                    </strong>
                  </div>
                  <div className={styles.detailRow}><span>Total Paid</span><strong>₹{booking.totalAmount?.toLocaleString('en-IN')}</strong></div>
                  <div className={styles.detailRow}><span>Payment</span><strong>{booking.payment?.status}</strong></div>
                  {booking.payment?.transactionId && (
                    <div className={styles.detailRow}>
                      <span>Transaction ID</span>
                      <strong style={{fontSize:'12px'}}>{booking.payment.transactionId}</strong>
                    </div>
                  )}
                </div>

                <div className={styles.btnRow}>
                  <button onClick={() => navigate('/bookings')} className={styles.nextBtn}>
                    View My Bookings
                  </button>
                  <button onClick={() => navigate('/hotels')} className={styles.backBtn}>
                    Book More
                  </button>
                </div>
              </div>
            )}
          </div>

          {/* Order Summary */}
          <div className={styles.summary}>
            <h3>Order Summary</h3>
            {items.map(item => (
              <div key={item.cartItemId} className={styles.summaryItem}>
                <div>
                  <p className={styles.summaryHotel}>{item.hotelName}</p>
                  <p className={styles.summaryRoom}>{item.roomTypeName} · {item.nights} nights</p>
                  <p className={styles.summaryDates}>
                    {new Date(item.checkIn).toLocaleDateString('en-IN')} →{' '}
                    {new Date(item.checkOut).toLocaleDateString('en-IN')}
                  </p>
                </div>
                <span>₹{(item.totalPrice || item.pricePerNight * item.nights).toLocaleString('en-IN')}</span>
              </div>
            ))}
            <div className={styles.summaryTotal}>
              <strong>Total</strong>
              <strong className={styles.totalAmt}>₹{total.toLocaleString('en-IN')}</strong>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
