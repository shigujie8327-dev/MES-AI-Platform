const numberFormatter = new Intl.NumberFormat('en-US', { maximumFractionDigits: 1 })

export function formatPercent(value: number): string {
  return `${numberFormatter.format(value * 100)}%`
}

export function formatMinutes(value: number): string {
  return `${numberFormatter.format(value)} min`
}

export function formatDateTime(value: string | Date): string {
  const date = typeof value === 'string' ? new Date(value) : value
  return new Intl.DateTimeFormat('en-GB', {
    day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit', second: '2-digit',
  }).format(date)
}

export function formatTime(value: string | Date): string {
  const date = typeof value === 'string' ? new Date(value) : value
  return new Intl.DateTimeFormat('en-GB', {
    hour: '2-digit', minute: '2-digit', hour12: false, timeZone: 'UTC',
  }).format(date)
}

export function formatQuantity(value: number): string {
  return numberFormatter.format(value)
}
