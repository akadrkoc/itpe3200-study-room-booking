// Same date format as Subapp 1, to keep it consistent between apps, Ex: "Mon 3 Nov, HH:MM"
const dateTime = new Intl.DateTimeFormat('en-GB', {
  weekday: 'short',
  day: 'numeric',
  month: 'short',
  hour: '2-digit',
  minute: '2-digit',
})

const timeOnly = new Intl.DateTimeFormat('en-GB', {
  hour: '2-digit',
  minute: '2-digit',
})

export function formatDateTime(value) {
  return dateTime.format(new Date(value))
}

export function formatTime(value) {
  return timeOnly.format(new Date(value))
}

// Value for <input type="datetime-local">, for example "2026-11-21T14:00".
// Works both for dates from the API and for Date objects.
export function toDateTimeInput(value) {
  const date = new Date(value)
  const pad = (number) => String(number).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}` +
    `T${pad(date.getHours())}:${pad(date.getMinutes())}`
}
