import { formatDistanceToNow } from 'date-fns'
import { AlertTriangle, ArrowRight, BellRing, Check, CheckCheck, CircleDot, Clock3, Sparkles, UserRound } from 'lucide-react'
import { useEffect, useMemo, useState } from 'react'
import { AiBadge, PriorityBadge, SourceBadge } from '../components/badges'
import type { ActionTask, Message, Source } from '../types'

type Filter = 'All' | 'Action Required' | 'Waiting' | 'FYI' | 'Unread'

function Flag({ value }: { value: boolean }) {
  return value ? <Check className="text-emerald-600" size={18} /> : <span className="text-slate-300">-</span>
}

function SummaryCard({ label, value, hint, tone, icon }: { label: string; value: number; hint: string; tone: string; icon: React.ReactNode }) {
  return (
    <div className={`rounded-2xl border p-4 shadow-sm ${tone}`}>
      <div className="flex items-start justify-between gap-3">
        <div>
          <p className="text-xs font-semibold uppercase tracking-[0.18em] text-slate-500">{label}</p>
          <p className="mt-3 text-3xl font-bold text-slate-950">{value}</p>
          <p className="mt-2 text-sm text-slate-500">{hint}</p>
        </div>
        <div className="rounded-2xl bg-white/80 p-3 text-slate-700 shadow-sm">{icon}</div>
      </div>
    </div>
  )
}

function InsightCard({ label, value, emphasized = false }: { label: string; value: React.ReactNode; emphasized?: boolean }) {
  return (
    <div className={`rounded-2xl border p-4 ${emphasized ? 'border-blue-200 bg-blue-50/80' : 'border-slate-200 bg-slate-50/80'}`}>
      <p className="text-xs font-semibold uppercase tracking-[0.18em] text-slate-500">{label}</p>
      <div className={`mt-3 text-sm ${emphasized ? 'font-semibold text-slate-950' : 'text-slate-700'}`}>{value}</div>
    </div>
  )
}

export function InboxPage({
  messages,
  tasks,
  onCreateTask,
  onMarkReviewed,
}: {
  messages: Message[]
  tasks: ActionTask[]
  onCreateTask: (message: Message) => void
  onMarkReviewed: (id: string) => void
}) {
  const [selectedId, setSelectedId] = useState(messages[0]?.id ?? '')
  const [filter, setFilter] = useState<Filter>('All')
  const [source, setSource] = useState<Source | 'All'>('All')

  useEffect(() => {
    if (!messages.length) return
    if (!messages.some((message) => message.id === selectedId)) {
      setSelectedId(messages[0].id)
    }
  }, [messages, selectedId])

  const filtered = useMemo(() => messages.filter((message) => {
    if (source !== 'All' && message.source !== source) return false
    if (filter === 'Action Required') return !!message.analysis?.isActionRequired
    if (filter === 'Waiting') return !!message.analysis?.isWaitingForReply
    if (filter === 'FYI') return !!message.analysis?.isFYI
    if (filter === 'Unread') return !message.isProcessed
    return true
  }), [filter, messages, source])

  const selected = filtered.find((message) => message.id === selectedId) ?? filtered[0] ?? messages[0]
  const relatedTasks = tasks.filter((task) => task.sourceMessage?.id === selected?.id)

  const summary = useMemo(() => ({
    actionRequired: messages.filter((message) => message.analysis?.isActionRequired).length,
    waiting: messages.filter((message) => message.analysis?.isWaitingForReply).length,
    risk: messages.filter((message) => message.analysis?.hasRisk).length,
    unread: messages.filter((message) => !message.isProcessed).length,
  }), [messages])

  return (
    <div className="min-h-screen bg-slate-50">
      <header className="border-b border-slate-200 bg-white/90 px-8 py-6 backdrop-blur">
        <div className="flex flex-wrap items-end justify-between gap-6">
          <div>
            <p className="text-xs font-semibold uppercase tracking-[0.22em] text-blue-600">Daily triage</p>
            <h2 className="mt-2 text-3xl font-bold tracking-tight text-slate-950">Inbox</h2>
            <p className="mt-2 max-w-2xl text-sm text-slate-500">
              Review what needs attention first, see why it matters, and turn important messages into follow-up work without leaving context behind.
            </p>
          </div>
          <div className="flex flex-wrap items-center gap-2 rounded-2xl border border-slate-200 bg-slate-50 px-3 py-2 shadow-sm">
            {(['All', 'Gmail', 'Slack'] as Array<Source | 'All'>).map((item) => (
              <button
                key={item}
                onClick={() => setSource(item)}
                className={`rounded-full px-4 py-2 text-sm font-medium transition ${source === item ? 'bg-blue-600 text-white shadow-sm' : 'text-slate-600 hover:bg-white hover:text-slate-950'}`}
              >
                {item}
              </button>
            ))}
          </div>
        </div>
        <div className="mt-6 grid gap-4 xl:grid-cols-[1fr_22rem]">
          <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
            <SummaryCard label="Needs Action" value={summary.actionRequired} hint="Messages that likely require a decision or reply." tone="border-red-100 bg-red-50/60" icon={<BellRing size={18} />} />
            <SummaryCard label="Waiting On You" value={summary.waiting} hint="People or teams currently blocked on your response." tone="border-amber-100 bg-amber-50/70" icon={<Clock3 size={18} />} />
            <SummaryCard label="High Risk" value={summary.risk} hint="Messages where delay could create downstream issues." tone="border-violet-100 bg-violet-50/70" icon={<AlertTriangle size={18} />} />
            <SummaryCard label="Unread Queue" value={summary.unread} hint="New items still needing human review." tone="border-blue-100 bg-blue-50/70" icon={<CircleDot size={18} />} />
          </div>
          <div className="rounded-2xl border border-slate-200 bg-slate-50 p-4 shadow-sm">
            <p className="text-xs font-semibold uppercase tracking-[0.18em] text-slate-500">Filter by intent</p>
            <div className="mt-3 flex flex-wrap gap-2">
              {(['All', 'Action Required', 'Waiting', 'FYI', 'Unread'] as Filter[]).map((item) => (
                <button
                  key={item}
                  onClick={() => setFilter(item)}
                  className={`rounded-full px-4 py-2 text-sm font-medium transition ${filter === item ? 'bg-slate-950 text-white' : 'bg-white text-slate-600 hover:bg-slate-100 hover:text-slate-950'}`}
                >
                  {item}
                </button>
              ))}
            </div>
          </div>
        </div>
      </header>

      <div className="grid min-h-[calc(100vh-17rem)] grid-cols-1 xl:grid-cols-[25rem_minmax(0,1fr)]">
        <section className="border-r border-slate-200 bg-white">
          <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4">
            <div>
              <h3 className="text-sm font-semibold uppercase tracking-[0.18em] text-slate-500">Priority queue</h3>
              <p className="mt-1 text-sm text-slate-500">{filtered.length} messages match the current filter.</p>
            </div>
          </div>
          <div className="max-h-[calc(100vh-21rem)] overflow-y-auto">
            {filtered.map((message) => {
              const active = selected?.id === message.id
              const unread = !message.isProcessed
              return (
                <button
                  key={message.id}
                  onClick={() => setSelectedId(message.id)}
                  className={`block w-full border-b border-slate-100 px-6 py-5 text-left transition ${active ? 'bg-blue-50/70' : 'hover:bg-slate-50'}`}
                >
                  <div className="flex items-start justify-between gap-4">
                    <div className="flex min-w-0 items-center gap-2">
                      <SourceBadge source={message.source} />
                      {message.analysis && <PriorityBadge priority={message.analysis.priority} />}
                      {unread && <span className="rounded-full bg-blue-600 px-2 py-0.5 text-[10px] font-semibold uppercase tracking-wide text-white">New</span>}
                    </div>
                    <span className="shrink-0 text-xs text-slate-400">
                      {formatDistanceToNow(new Date(message.receivedAt), { addSuffix: true })}
                    </span>
                  </div>
                  <div className="mt-3 flex items-start justify-between gap-3">
                    <div className="min-w-0">
                      <div className="truncate text-base font-semibold text-slate-950">{message.senderName}</div>
                      <div className="mt-1 truncate text-sm font-medium text-slate-700">{message.subject}</div>
                    </div>
                    {message.analysis && <AiBadge type={message.analysis.messageType} />}
                  </div>
                  <p className="mt-3 line-clamp-2 text-sm leading-6 text-slate-500">{message.body}</p>
                  <div className="mt-4 flex items-center justify-between text-xs text-slate-400">
                    <span className="truncate">{message.channelOrThread}</span>
                    {message.analysis?.deadline && <span>Deadline: {message.analysis.deadline}</span>}
                  </div>
                </button>
              )
            })}
            {!filtered.length && (
              <div className="grid min-h-[20rem] place-items-center px-6 text-center text-sm text-slate-500">
                No messages match the current filter.
              </div>
            )}
          </div>
        </section>

        <section className="bg-slate-50 px-8 py-8">
          {selected ? (
            <div className="mx-auto max-w-5xl space-y-6">
              <div className="rounded-3xl border border-slate-200 bg-white p-7 shadow-sm">
                <div className="flex flex-wrap items-start justify-between gap-4">
                  <div className="space-y-3">
                    <div className="flex flex-wrap items-center gap-2">
                      <SourceBadge source={selected.source} />
                      {selected.analysis && <PriorityBadge priority={selected.analysis.priority} />}
                      {selected.analysis && <AiBadge type={selected.analysis.messageType} />}
                    </div>
                    <h3 className="max-w-4xl text-3xl font-bold tracking-tight text-slate-950">{selected.subject}</h3>
                    <p className="text-sm text-slate-500">
                      From {selected.senderName} &lt;{selected.senderEmail}&gt; in {selected.channelOrThread}
                    </p>
                  </div>
                  <div className="text-right text-sm text-slate-400">
                    {formatDistanceToNow(new Date(selected.receivedAt), { addSuffix: true })}
                  </div>
                </div>

                <div className="mt-5 flex flex-wrap gap-3">
                  <button
                    onClick={() => onCreateTask(selected)}
                    className="inline-flex items-center gap-2 rounded-xl bg-slate-950 px-4 py-2.5 text-sm font-semibold text-white transition hover:bg-slate-800"
                  >
                    Create task
                    <ArrowRight size={16} />
                  </button>
                  {!selected.isProcessed && (
                    <button
                      onClick={() => onMarkReviewed(selected.id)}
                      className="inline-flex items-center gap-2 rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 transition hover:bg-slate-50"
                    >
                      <CheckCheck size={16} />
                      Mark reviewed
                    </button>
                  )}
                </div>

                <div className="mt-6 rounded-2xl bg-slate-50 p-5 text-sm leading-7 text-slate-700">
                  {selected.body}
                </div>
              </div>

              {selected.analysis ? (
                <div className="grid gap-6 xl:grid-cols-[minmax(0,1fr)_19rem]">
                  <div className="rounded-3xl border border-slate-200 bg-white p-7 shadow-sm">
                    <div className="flex items-center gap-3">
                      <div className="rounded-2xl bg-blue-50 p-3 text-blue-600">
                        <Sparkles size={20} />
                      </div>
                      <div>
                        <h4 className="text-2xl font-bold tracking-tight text-slate-950">AI Analysis</h4>
                        <p className="mt-1 text-sm text-slate-500">A triage view of why this message matters and what to do next.</p>
                      </div>
                    </div>

                    <div className="mt-6 grid gap-4 md:grid-cols-2 xl:grid-cols-3">
                      <InsightCard label="Relevant to you" value={<Flag value={selected.analysis.isMentioned} />} />
                      <InsightCard label="Action needed" value={<Flag value={selected.analysis.isActionRequired} />} emphasized={selected.analysis.isActionRequired} />
                      <InsightCard label="Someone waiting" value={<Flag value={selected.analysis.isWaitingForReply} />} emphasized={selected.analysis.isWaitingForReply} />
                      <InsightCard label="Risk if no reply" value={<Flag value={selected.analysis.hasRisk} />} emphasized={selected.analysis.hasRisk} />
                      <InsightCard label="Deadline" value={selected.analysis.deadline || 'No explicit deadline detected'} emphasized={!!selected.analysis.deadline} />
                      <InsightCard label="Priority" value={<PriorityBadge priority={selected.analysis.priority} />} emphasized={selected.analysis.priority === 'High' || selected.analysis.priority === 'Critical'} />
                    </div>

                    <div className="mt-5 rounded-2xl border border-slate-200 bg-slate-50 p-5">
                      <p className="text-xs font-semibold uppercase tracking-[0.18em] text-slate-500">AI summary</p>
                      <p className="mt-3 text-lg leading-8 text-slate-800">{selected.analysis.summary}</p>
                    </div>

                    <div className="mt-5 rounded-2xl border border-blue-100 bg-blue-50 p-5">
                      <p className="text-xs font-semibold uppercase tracking-[0.18em] text-blue-700">Suggested next step</p>
                      <p className="mt-3 text-sm leading-7 text-blue-950">
                        {selected.analysis.suggestedAction || 'No explicit follow-up action was suggested for this message.'}
                      </p>
                    </div>
                  </div>

                  <div className="space-y-6">
                    <div className="rounded-3xl border border-slate-200 bg-white p-6 shadow-sm">
                      <h5 className="text-sm font-semibold uppercase tracking-[0.18em] text-slate-500">Confidence</h5>
                      <p className="mt-3 text-3xl font-bold text-slate-950">{Math.round(selected.analysis.relevanceScore * 100)}%</p>
                      <div className="mt-4 h-2 rounded-full bg-slate-100">
                        <div
                          className="h-2 rounded-full bg-blue-600"
                          style={{ width: `${Math.round(selected.analysis.relevanceScore * 100)}%` }}
                        />
                      </div>
                      <p className="mt-3 text-sm text-slate-500">How strongly the model believes this message deserves attention.</p>
                    </div>

                    <div className="rounded-3xl border border-slate-200 bg-white p-6 shadow-sm">
                      <div className="flex items-center gap-3">
                        <div className="rounded-2xl bg-amber-50 p-3 text-amber-600">
                          <UserRound size={18} />
                        </div>
                        <div>
                          <h5 className="text-lg font-semibold text-slate-950">Related tasks</h5>
                          <p className="text-sm text-slate-500">Tasks linked to this conversation.</p>
                        </div>
                      </div>
                      <div className="mt-4 space-y-3">
                        {relatedTasks.length ? relatedTasks.map((task) => (
                          <div key={task.id} className="rounded-2xl border border-slate-200 bg-slate-50 p-4">
                            <div className="flex items-start justify-between gap-3">
                              <p className="font-semibold text-slate-900">{task.title}</p>
                              <PriorityBadge priority={task.priority} />
                            </div>
                            {task.deadline && <p className="mt-2 text-xs text-slate-500">Deadline: {task.deadline}</p>}
                          </div>
                        )) : (
                          <div className="rounded-2xl border border-dashed border-slate-200 bg-slate-50 p-5 text-sm text-slate-500">
                            No related task yet. Create one from this message to turn it into a tracked follow-up.
                          </div>
                        )}
                      </div>
                    </div>
                  </div>
                </div>
              ) : (
                <div className="rounded-3xl border border-dashed border-slate-300 bg-white p-12 text-center shadow-sm">
                  <div className="mx-auto flex h-14 w-14 items-center justify-center rounded-full bg-amber-100 text-amber-600">
                    <Sparkles size={22} />
                  </div>
                  <h4 className="mt-5 text-2xl font-bold text-slate-950">AI analysis pending</h4>
                  <p className="mt-3 text-sm text-slate-500">This message is in the queue. Once analysis completes, Pulse will classify urgency, risk, and the likely next action.</p>
                </div>
              )}
            </div>
          ) : (
            <div className="grid h-full place-items-center text-slate-500">No messages found.</div>
          )}
        </section>
      </div>
    </div>
  )
}
