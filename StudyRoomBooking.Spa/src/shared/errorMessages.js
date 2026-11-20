// Turns an error from apiRequest into messages the user can read.
// The API answers in three ways: plain text (for example "This booking is full."),
// a list of Identity errors when registering, or validation errors per field.
export function getErrorMessages(error, fallback) {
  const body = error?.body

  if (typeof body === 'string' && body.trim() !== '') {
    return [body]
  }

  if (Array.isArray(body)) {
    return body.map((item) => item.description ?? String(item))
  }

  if (body?.errors) {
    return Object.values(body.errors).flat()
  }

  return [fallback]
}
