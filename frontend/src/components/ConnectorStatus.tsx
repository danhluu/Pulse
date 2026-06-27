import { formatDistanceToNow } from 'date-fns'
import { CheckCircle2, Mail, MessageSquareText } from 'lucide-react'
import { useEffect, useState } from 'react'
import { getConnectorStatus } from '../api/pulseApi'
import type { ConnectorStatusResponse } from '../types'

export function ConnectorStatus() {
  const [status, setStatus] = useState<ConnectorStatusResponse | null>(null)

  useEffect(() => {
    const load = async () => {
      try {
        setStatus(await getConnectorStatus())
      } catch {
        setStatus(null)
      }
    }

    void load()
    const timer = window.setInterval(load, 30000)
    return () => window.clearInterval(timer)
  }, [])

  const gmailConnected = status?.gmail.connected ?? false
  const slackConnected = status?.slack.connected ?? false
  const totalMessages = (status?.gmail.messageCount ?? 0) + (status?.slack.messageCount ?? 0)

  return (
    <div className="border-t border-white/10 p-4 text-xs text-slate-300">
      <div className="rounded-2xl border border-white/10 bg-white/5 p-4 shadow-[0_20px_40px_rgba(15,23,42,0.18)]">
        <div className="flex items-center justify-between gap-3">
          <div className="flex items-center gap-2">
            <CheckCircle2 size={14} className="text-emerald-300" />
            <p className="font-semibold uppercase tracking-[0.18em] text-slate-400">Connectors</p>
          </div>
          <span className="rounded-full bg-white/10 px-2 py-1 text-[11px] font-medium text-slate-200">
            {totalMessages} total
          </span>
        </div>

        <div className="mt-4 space-y-3">
          <div className="rounded-2xl bg-black/10 p-3">
            <div className="flex items-center justify-between gap-3">
              <span className="flex items-center gap-2 font-medium text-white">
                <Mail size={14} />
                Gmail
              </span>
              <span className={`rounded-full px-2 py-0.5 text-[11px] font-semibold ${gmailConnected ? 'bg-emerald-500/15 text-emerald-300' : 'bg-red-500/15 text-red-300'}`}>
                {gmailConnected ? 'Connected' : 'Offline'}
              </span>
            </div>
            <p className="mt-2 text-[11px] text-slate-400">{status?.gmail.messageCount ?? 0} messages indexed</p>
            <p className="mt-1 text-[11px] text-slate-500">
              {status?.gmail.lastSync
                ? `Last sync ${formatDistanceToNow(new Date(status.gmail.lastSync), { addSuffix: true })}`
                : 'No sync yet'}
            </p>
          </div>

          <div className="rounded-2xl bg-black/10 p-3">
            <div className="flex items-center justify-between gap-3">
              <span className="flex items-center gap-2 font-medium text-white">
                <MessageSquareText size={14} />
                Slack
              </span>
              <span className={`rounded-full px-2 py-0.5 text-[11px] font-semibold ${slackConnected ? 'bg-emerald-500/15 text-emerald-300' : 'bg-red-500/15 text-red-300'}`}>
                {slackConnected ? 'Connected' : 'Offline'}
              </span>
            </div>
            <p className="mt-2 text-[11px] text-slate-400">
              {slackConnected
                ? `${status?.slack.workspace || 'Workspace connected'} - ${status?.slack.channelCount ?? 0} channels`
                : 'Socket Mode not configured'}
            </p>
            <p className="mt-1 text-[11px] text-slate-500">{status?.slack.messageCount ?? 0} messages indexed</p>
          </div>
        </div>
      </div>
    </div>
  )
}
