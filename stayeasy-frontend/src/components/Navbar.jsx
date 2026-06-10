import { useState, useRef, useEffect } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { useCart } from '../context/CartContext'
import { authService } from '../services/authService'
import { FaHotel, FaShoppingCart, FaUser, FaSignOutAlt, FaTachometerAlt, FaChevronDown } from 'react-icons/fa'
import toast from 'react-hot-toast'
import styles from './Navbar.module.css'

export default function Navbar() {
  const { user, logout, isAdmin } = useAuth()
  const { cartCount } = useCart()
  const navigate = useNavigate()
  const [dropOpen, setDropOpen] = useState(false)
  const dropRef = useRef(null)

  useEffect(() => {
    const handler = (e) => {
      if (dropRef.current && !dropRef.current.contains(e.target))
        setDropOpen(false)
    }
    document.addEventListener('mousedown', handler)
    return () => document.removeEventListener('mousedown', handler)
  }, [])

  const handleLogout = async () => {
    try {
      const refreshToken = localStorage.getItem('refreshToken')
      if (refreshToken) await authService.logout({ refreshToken })
    } catch { /* silent */ }
    logout()
    setDropOpen(false)
    toast.success('Logged out successfully')
    navigate('/')
  }
  

  const rawEmail  = user?.email?.split('@')[0] || ''
  const separator = rawEmail.includes('_') ? '_'
                  : rawEmail.includes('.') ? '.'
                  : null

  const firstName = user?.firstName
                 || (separator ? rawEmail.split(separator)[0] : rawEmail)
                 || 'User'

  const lastName  = user?.lastName
                 || (separator ? rawEmail.split(separator)[1] : '')
                 || ''

  const fullName  = lastName ? `${firstName} ${lastName}` : firstName

  return (
    <nav className={styles.nav}>
      <div className={styles.container}>
        <Link to="/" className={styles.brand}>
          <FaHotel className={styles.brandIcon} />
          <span>StayEasy</span>
        </Link>

        <div className={styles.links}>
          <Link to="/hotels" className={styles.link}>Hotels</Link>

          {user ? (
            <>
              {isAdmin() ? (
                <Link to="/admin" className={styles.link}>
                  <FaTachometerAlt /> Dashboard
                </Link>
              ) : (
                <>
                  <Link to="/cart" className={styles.cartLink}>
                    <FaShoppingCart />
                    {cartCount > 0 && <span className={styles.badge}>{cartCount}</span>}
                  </Link>
                  <Link to="/bookings" className={styles.link}>My Bookings</Link>
                </>
              )}

              {/* ── User Dropdown ─────────────────────────────── */}
              <div className={styles.userDropWrapper} ref={dropRef}>
                <button
                  className={styles.userMenuBtn}
                  onClick={() => setDropOpen(p => !p)}
                >
                  <FaUser className={styles.userIcon} />
                  <span className={styles.userName}>{fullName}</span>
                  <FaChevronDown className={`${styles.chevron} ${dropOpen ? styles.chevronUp : ''}`} />
                </button>

                {dropOpen && (
                  <div className={styles.dropdown}>
                    <div className={styles.dropHeader}>Signed in as</div>

                    <div className={styles.dropItem}>
                      <span className={styles.dropLabel}>First Name</span>
                      <span className={styles.dropValue}>{firstName}</span>
                    </div>

                    <div className={styles.dropItem}>
                      <span className={styles.dropLabel}>Last Name</span>
                      <span className={styles.dropValue}>{lastName || '—'}</span>
                    </div>

                    <div className={styles.dropItem}>
                      <span className={styles.dropLabel}>Full Name</span>
                      <span className={styles.dropValue}>{fullName}</span>
                    </div>

                    <div className={styles.dropDivider} />

                    <button onClick={handleLogout} className={styles.dropLogout}>
                      <FaSignOutAlt /> Logout
                    </button>
                  </div>
                )}
              </div>
            </>
          ) : (
            <div className={styles.authLinks}>
              <Link to="/login" className={styles.loginBtn}>Login</Link>
              <Link to="/signup" className={styles.signupBtn}>Sign Up</Link>
            </div>
          )}
        </div>
      </div>
    </nav>
  )
}
