// Son teslim tarihini ve kalan süreyi okunaklı Türkçe metne çevirir.

const dateFormatter = new Intl.DateTimeFormat('tr-TR', {
  day: 'numeric',
  month: 'long',
  weekday: 'long',
  hour: '2-digit',
  minute: '2-digit',
})

export function formatDate(iso: string) {
  return dateFormatter.format(new Date(iso))
}

export type DueTone = 'overdue' | 'urgent' | 'soon' | 'normal'

export function dueInfo(iso: string, now = new Date()): { text: string; tone: DueTone } {
  const diffMs = new Date(iso).getTime() - now.getTime()
  const minutes = Math.round(Math.abs(diffMs) / 60000)
  const hours = Math.floor(minutes / 60)
  const days = Math.floor(hours / 24)

  if (diffMs < 0) {
    if (minutes < 1) return { text: 'Süresi az önce doldu', tone: 'overdue' }
    const ago = days >= 1 ? `${days} gün` : hours >= 1 ? `${hours} saat` : `${minutes} dakika`
    return { text: `Süresi doldu (${ago} önce)`, tone: 'overdue' }
  }

  let text: string
  if (days >= 1) text = `${days} gün ${hours % 24 ? `${hours % 24} saat ` : ''}kaldı`
  else if (hours >= 1) text = `${hours} saat ${minutes % 60 ? `${minutes % 60} dk ` : ''}kaldı`
  else text = `${Math.max(minutes, 1)} dakika kaldı`

  const tone: DueTone = hours < 24 ? 'urgent' : days < 3 ? 'soon' : 'normal'
  return { text, tone }
}

/** <input type="datetime-local"> için yerel saatle "YYYY-MM-DDTHH:mm" üretir. */
export function toLocalInputValue(date: Date) {
  const pad = (n: number) => String(n).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`
}
