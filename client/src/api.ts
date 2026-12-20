// API çağrıları için küçük yardımcı. Hata durumunda kullanıcıya gösterilebilir Türkçe mesaj üretir.

export class ApiError extends Error {
  status: number
  fieldErrors: Record<string, string[]>

  constructor(status: number, message: string, fieldErrors: Record<string, string[]> = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

type ProblemDetails = {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export async function api<T>(path: string, options: RequestInit = {}): Promise<T> {
  const isForm = options.body instanceof FormData
  const headers = new Headers(options.headers)
  if (options.body && !isForm) headers.set('Content-Type', 'application/json')

  let res: Response
  try {
    res = await fetch(`/api${path}`, { ...options, headers, credentials: 'same-origin' })
  } catch {
    throw new ApiError(0, 'Sunucuya ulaşılamadı. İnternet bağlantınızı kontrol edin.')
  }

  if (res.status === 204) return undefined as T

  const text = await res.text()
  const data = text ? JSON.parse(text) : undefined

  if (!res.ok) {
    const problem = (data ?? {}) as ProblemDetails
    const fieldErrors: Record<string, string[]> = {}
    for (const [key, messages] of Object.entries(problem.errors ?? {})) {
      // Alan adlarını küçük harfe çevir (Email -> email) ki formda kolay eşleşsin.
      const field = key.charAt(0).toLowerCase() + key.slice(1)
      fieldErrors[field] = messages
    }
    const firstFieldError = Object.values(fieldErrors)[0]?.[0]
    const message =
      problem.detail ??
      (Object.keys(fieldErrors).length ? firstFieldError : undefined) ??
      problem.title ??
      defaultMessage(res.status)
    throw new ApiError(res.status, message, fieldErrors)
  }

  return data as T
}

function defaultMessage(status: number) {
  switch (status) {
    case 401:
      return 'Lütfen giriş yapın.'
    case 403:
      return 'Bu işlem için yetkiniz yok.'
    case 404:
      return 'Aradığınız kayıt bulunamadı.'
    default:
      return 'Bir hata oluştu. Lütfen tekrar deneyin.'
  }
}

export const jsonBody = (value: unknown) => JSON.stringify(value)
