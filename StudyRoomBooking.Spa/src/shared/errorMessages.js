// Turns an error from apiRequest into messages the user can read.
// The API answers in three ways: plain text (for example "This booking is full."),
// a list of Identity errors when registering, or validation errors per field.
export function getErrorMessages(error, fallback) {
  // These come without a text from the API
  if (error?.status === 401) {
    return ['Your login has expired. Please log in again.']
  }
  if (error?.status === 403) {
    return ['You are not allowed to change this.']
  }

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
