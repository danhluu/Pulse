import type { MessageType, Priority, Source } from '../types'

export function SourceBadge({ source }: { source: Source }) {
  const classes = source === 'Gmail' ? 'bg-blue-100 text-blue-700 dark:bg-blue-500/20 dark:text-blue-200' : source === 'Slack' ? 'bg-green-100 text-green-700 dark:bg-green-500/20 dark:text-green-200' : 'bg-sky-100 text-sky-700 dark:bg-sky-500/20 dark:text-sky-200'
  return <span className={`rounded-full px-2 py-0.5 text-xs font-semibold ${classes}`}>{source}</span>
}

export function PriorityBadge({ priority }: { priority: Priority }) {
  const classes = {
    Low: 'bg-slate-100 text-slate-700 dark:bg-slate-700 dark:text-slate-200',
    Medium: 'bg-blue-100 text-blue-700 dark:bg-blue-500/20 dark:text-blue-200',
    High: 'bg-orange-100 text-orange-700 dark:bg-orange-500/20 dark:text-orange-200',
    Critical: 'bg-red-100 text-red-700 dark:bg-red-500/20 dark:text-red-200',
  }[priority]
  return <span className={`rounded-full px-2 py-0.5 text-xs font-semibold ${classes}`}>{priority}</span>
}

export function AiBadge({ type }: { type: MessageType }) {
  const classes = {
    Unknown: 'bg-slate-100 text-slate-600 dark:bg-slate-700 dark:text-slate-300',
    ActionRequired: 'bg-red-100 text-red-700 dark:bg-red-500/20 dark:text-red-200',
    FYI: 'bg-gray-100 text-gray-700 dark:bg-gray-700 dark:text-gray-200',
    MentionOnly: 'bg-purple-100 text-purple-700 dark:bg-purple-500/20 dark:text-purple-200',
    WaitingForReply: 'bg-orange-100 text-orange-700 dark:bg-orange-500/20 dark:text-orange-200',
    Deadline: 'bg-yellow-100 text-yellow-800 dark:bg-yellow-500/20 dark:text-yellow-100',
  }[type]
  return <span className={`rounded-full px-2 py-0.5 text-xs font-semibold ${classes}`}>{type}</span>
}
