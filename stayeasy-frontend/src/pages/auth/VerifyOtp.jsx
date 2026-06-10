import { useState, useEffect } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { authService } from '../../services/authService'
import toast from 'react-hot-toast'
import { FaEnvelope } from 'react-icons/fa'
import styles from './Auth.module.css'

export default function VerifyOtp() {
  const [searchParams] = useSearchParams()
  const email = searchParams.get('email') || ''
  const [otp, setOtp] = useState('')
  const [loading, setLoading] = useState(false)
  const [resending, setResending] = useState(false)
  const navigate = useNavigate()

  const handleVerify = async (e) => {
    e.preventDefault()
    if (otp.length !== 6) return toast.error('OTP must be 6 digits')
    setLoading(true)
    try {
      await authService.verifyOtp({ email, otpCode: otp })
      toast.success('Email verified! You can now log in.')
      navigate('/login')
    } catch (err) {
      toast.error(err.response?.data?.message || 'Invalid OTP')
    } finally {
      setLoading(false)
    }
  }

  const handleResend = async () => {
    setResending(true)
    try {
      await authService.resendOtp({ email })
      toast.success('OTP resent! Check your inbox.')
      setOtp('')
    } catch (err) {
      toast.error(err.response?.data?.message || 'Failed to resend OTP')
    } finally {
      setResending(false)
    }
  }

  return (
    <div className={styles.page}>
      <div className={styles.card}>
        <div className={styles.header}>
          <FaEnvelope className={styles.logo} style={{ color: 'var(--accent)' }} />
          <h1 className={styles.title}>Verify Your Email</h1>
          <p className={styles.subtitle}>
            We sent a 6-digit OTP to <strong>{email}</strong>
          </p>
        </div>
        <form onSubmit={handleVerify} className={styles.form}>
          <div className={styles.field}>
            <label>Enter OTP</label>
            <input
              type="text"
              placeholder="123456"
              maxLength={6}
              value={otp}
              onChange={e => setOtp(e.target.value.replace(/\D/g, ''))}
              className={styles.input}
              style={{ textAlign: 'center', fontSize: '24px', letterSpacing: '8px' }}
            />
          </div>
          <button type="submit" className={styles.submitBtn} disabled={loading}>
            {loading ? 'Verifying...' : 'Verify Email'}
          </button>
        </form>
        <p className={styles.footer}>
          Didn't receive the code?{' '}
          <button onClick={handleResend} disabled={resending} className={styles.link} style={{ background: 'none', border: 'none' }}>
            {resending ? 'Resending...' : 'Resend OTP'}
          </button>
        </p>
      </div>
    </div>
  )
}
