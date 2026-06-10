import styles from './StatusBadge.module.css'

const colorMap = {
  confirmed: 'green',
  pending:   'yellow',
  cancelled: 'red',
  failed:    'red',
  active:    'green',
  inactive:  'gray',
  success:   'green',
}

export default function StatusBadge({ status }) {
  const color = colorMap[status?.toLowerCase()] || 'gray'
  return (
    <span className={`${styles.badge} ${styles[color]}`}>
      {status}
    </span>
  )
}

