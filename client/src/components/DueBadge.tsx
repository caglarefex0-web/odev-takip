import { dueInfo } from '../due'

export default function DueBadge({ dueAt }: { dueAt: string }) {
  const { text, tone } = dueInfo(dueAt)
  return <span className={`due-badge due-${tone}`}>⏰ {text}</span>
}
