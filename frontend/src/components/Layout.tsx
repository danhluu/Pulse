import { Bell, CheckSquare, ContactRound, Inbox, Settings, Sparkles } from 'lucide-react'
import { ConnectorStatus } from './ConnectorStatus'

type Page = 'inbox' | 'tasks' | 'contacts' | 'settings'

export function Layout({ activePage, onPageChange, unreadCount, children }: { activePage: Page; onPageChange: (page: Page) => void; unreadCount: number; children: React.ReactNode }) {
  const items = [
    { id: 'inbox' as const, label: 'Inbox', icon: Inbox, badge: unreadCount },
    { id: 'tasks' as const, label: 'Tasks', icon: CheckSquare },
    { id: 'contacts' as const, label: 'Contacts', icon: ContactRound },
    { id: 'settings' as const, label: 'Settings', icon: Settings },
  ]

  return (
    <div className="flex min-h-screen bg-[radial-gradient(circle_at_top_left,_rgba(37,99,235,0.08),_transparent_26%),linear-gradient(180deg,#f8fafc_0%,#eef2ff_100%)] text-slate-950 dark:bg-slate-950 dark:text-slate-100">
      <aside className="fixed inset-y-0 left-0 flex w-64 flex-col border-r border-white/8 bg-sidebar text-white shadow-2xl">
        <div className="border-b border-white/10 p-6">
          <div className="flex items-center gap-3">
            <div className="rounded-2xl bg-blue-500 p-2.5 shadow-lg shadow-blue-500/30"><Bell size={24} /></div>
            <div>
              <h1 className="text-xl font-bold">Pulse</h1>
              <p className="text-xs text-slate-400">AI Work Assistant</p>
            </div>
          </div>
          <div className="mt-5 rounded-2xl border border-white/10 bg-white/5 p-4">
            <div className="flex items-start gap-3">
              <div className="rounded-xl bg-white/10 p-2 text-blue-200">
                <Sparkles size={16} />
              </div>
              <div>
                <p className="text-sm font-semibold text-white">Today&apos;s focus</p>
                <p className="mt-1 text-xs leading-5 text-slate-400">Turn scattered work messages into a triaged queue, action list, and contact map.</p>
              </div>
            </div>
          </div>
        </div>
        <nav className="flex-1 space-y-1 px-3 py-4">
          {items.map((item) => {
            const Icon = item.icon
            const active = activePage === item.id
            return (
              <button key={item.id} onClick={() => onPageChange(item.id)} className={`flex w-full items-center justify-between rounded-2xl px-3.5 py-3 text-sm font-medium transition ${active ? 'bg-white text-slate-950 shadow-lg shadow-black/10' : 'text-slate-300 hover:bg-white/8 hover:text-white'}`}>
                <span className="flex items-center gap-3"><Icon size={18} />{item.label}</span>
                {!!item.badge && <span className="rounded-full bg-red-500 px-2 py-0.5 text-xs text-white">{item.badge}</span>}
              </button>
            )
          })}
        </nav>
        <div className="px-4 pb-3 text-xs text-slate-500">
          Submission build
          <p className="mt-1 text-[11px] leading-5 text-slate-400">Inbox triage, tasks, contacts, and connector status in one local-first workspace.</p>
        </div>
        <ConnectorStatus />
      </aside>
      <main className="ml-64 min-h-screen flex-1 overflow-hidden">{children}</main>
    </div>
  )
}
