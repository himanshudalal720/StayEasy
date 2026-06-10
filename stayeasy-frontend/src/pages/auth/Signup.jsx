import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { authService } from '../../services/authService'
import toast from 'react-hot-toast'
import { FaHotel, FaEye, FaEyeSlash } from 'react-icons/fa'
import styles from './Auth.module.css'

export default function Signup() {
  const [form, setForm] = useState({ firstName: '', lastName: '', email: '', password: '', phoneNumber: '', role: 'Guest' })
  const [showPass, setShowPass] = useState(false)
  const [loading, setLoading] = useState(false)
  const navigate = useNavigate()

  const handleSubmit = async (e) => {
    e.preventDefault()
    if (!form.firstName || !form.email || !form.password) return toast.error('Please fill required fields')
    if (form.password.length < 6) return toast.error('Password must be at least 6 characters')
    setLoading(true)
    try {
      await authService.signup(form)
      toast.success('Account created! Please verify your email with the OTP sent.')
      navigate(`/verify-otp?email=${encodeURIComponent(form.email)}`)
    } catch (err) {
      toast.error(err.response?.data?.message || 'Signup failed')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className={styles.page}>
      <div className={styles.card}>
        <div className={styles.header}>
          <FaHotel className={styles.logo} />
          <h1 className={styles.title}>Create Account</h1>
          <p className={styles.subtitle}>Join StayEasy and start booking</p>
        </div>
        <form onSubmit={handleSubmit} className={styles.form}>
          <div className={styles.row}>
            <div className={styles.field}>
              <label>First Name *</label>
              <input placeholder="John" value={form.firstName}
                onChange={e => setForm({ ...form, firstName: e.target.value })} className={styles.input} />
            </div>
            <div className={styles.field}>
              <label>Last Name</label>
              <input placeholder="Doe" value={form.lastName}
                onChange={e => setForm({ ...form, lastName: e.target.value })} className={styles.input} />
            </div>
          </div>
          <div className={styles.field}>
            <label>Email Address *</label>
            <input type="email" placeholder="you@example.com" value={form.email}
              onChange={e => setForm({ ...form, email: e.target.value })} className={styles.input} />
          </div>
          <div className={styles.field}>
            <label>Phone Number</label>
            <input placeholder="+91 9876543210" value={form.phoneNumber}
              onChange={e => setForm({ ...form, phoneNumber: e.target.value })} className={styles.input} />
          </div>
          <div className={styles.field}>
            <label>Password *</label>
            <div className={styles.passWrapper}>
              <input type={showPass ? 'text' : 'password'} placeholder="Min 6 characters"
                value={form.password}
                onChange={e => setForm({ ...form, password: e.target.value })} className={styles.input} />
              <button type="button" className={styles.eyeBtn} onClick={() => setShowPass(!showPass)}>
                {showPass ? <FaEyeSlash /> : <FaEye />}
              </button>
            </div>
          </div>
          <div className={styles.field}>
            <label>Account Type</label>
            <select value={form.role} onChange={e => setForm({ ...form, role: e.target.value })} className={styles.input}>
              <option value="Guest">Guest</option>
              <option value="Admin">Admin</option>
            </select>
          </div>
          <button type="submit" className={styles.submitBtn} disabled={loading}>
            {loading ? 'Creating account...' : 'Create Account'}
          </button>
        </form>
        <p className={styles.footer}>
          Already have an account? <Link to="/login" className={styles.link}>Sign In</Link>
        </p>
      </div>
    </div>
  )
}
