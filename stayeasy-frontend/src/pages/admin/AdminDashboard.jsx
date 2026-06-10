import { useState, useEffect } from 'react'
import { adminService } from '../../services/adminService'
import StatusBadge from '../../components/StatusBadge'
import Spinner from '../../components/Spinner'
import toast from 'react-hot-toast'
import { FaUsers, FaCalendarCheck, FaChartLine, FaDollarSign } from 'react-icons/fa'
import styles from './AdminDashboard.module.css'

export default function AdminDashboard() {
  const [users, setUsers] = useState([])
  const [bookings, setBookings] = useState([])
  const [report, setReport] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    Promise.all([
      adminService.getUsers(),
      adminService.getBookings(),
      adminService.getRevenueReport()
    ])
      .then(([u, b, r]) => {
        setUsers(u.data)
        setBookings(b.data)
        setReport(r.data)
      })
      .catch(() => toast.error('Failed to load dashboard'))
      .finally(() => setLoading(false))
  }, [])

  if (loading) return <Spinner size="lg" text="Loading dashboard..." />

  return (
    <div className={styles.page}>
      <div className="container">
        <h1 className={styles.title}>Admin Dashboard</h1>

        <div className={styles.stats}>
          <div className={styles.stat}>
            <FaUsers className={styles.statIcon} style={{ color: '#3b82f6' }} />
            <div>
              <p className={styles.statLabel}>Total Users</p>
              <p className={styles.statValue}>{users.length}</p>
            </div>
          </div>
          <div className={styles.stat}>
            <FaCalendarCheck className={styles.statIcon} style={{ color: '#10b981' }} />
            <div>
              <p className={styles.statLabel}>Total Bookings</p>
              <p className={styles.statValue}>{report?.totalBookings || 0}</p>
            </div>
          </div>
          <div className={styles.stat}>
            <FaChartLine className={styles.statIcon} style={{ color: '#f59e0b' }} />
            <div>
              <p className={styles.statLabel}>Confirmed</p>
              <p className={styles.statValue}>{report?.confirmedBookings || 0}</p>
            </div>
          </div>
          <div className={styles.stat}>
            <FaDollarSign className={styles.statIcon} style={{ color: '#8b5cf6' }} />
            <div>
              <p className={styles.statLabel}>Revenue</p>
              <p className={styles.statValue}>₹{report?.totalRevenue?.toLocaleString() || 0}</p>
            </div>
          </div>
        </div>

        <div className={styles.tables}>
          <div className={styles.tableCard}>
            <h2>Recent Bookings</h2>
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Booking ID</th>
                  <th>User Email</th>
                  <th>Amount</th>
                  <th>Status</th>
                  <th>Date</th>
                </tr>
              </thead>
              <tbody>
                {bookings.slice(0, 10).map(b => (
                  <tr key={b.bookingId}>
                    <td>{b.bookingId.slice(0, 8).toUpperCase()}</td>
                    <td>{b.userEmail}</td>
                    <td>₹{b.totalAmount}</td>
                    <td><StatusBadge status={b.status} /></td>
                    <td>{new Date(b.createdAt).toLocaleDateString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className={styles.tableCard}>
            <h2>Users</h2>
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Role</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                {users.slice(0, 10).map(u => (
                  <tr key={u.userId}>
                    <td>{u.firstName} {u.lastName}</td>
                    <td>{u.email}</td>
                    <td><span className={styles.roleBadge}>{u.role}</span></td>
                    <td><StatusBadge status={u.status} /></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  )
}
