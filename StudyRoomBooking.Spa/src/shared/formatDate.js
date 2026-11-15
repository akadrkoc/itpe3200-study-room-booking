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