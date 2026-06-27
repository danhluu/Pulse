import { X } from 'lucide-react'
import type { ToastMessage } from '../types'

export function Toast({ toasts, onDismiss }: { toasts: ToastMessage[]; onDismiss: (id: string) => void }) {
  return (
    <div className="fixed right-5 top-5 z-50 flex w-96 max-w-[calc(100vw-2rem)] flex-col gap-3">
      {toasts.map((toast) => {
        const color = toast.tone === 'critical' ? 'border-red-500 bg-red-50 text-red-950 dark:bg-red-950 dark:text-red-50' : toast.tone === 'high' ? 'border-orange-500 bg-orange-50 text-orange-950 dark:bg-orange-950 dark:text-orange-50' : 'border-blue-500 bg-blue-50 text-blue-950 dark:bg-blue-950 dark:text-blue-50'
        return (
          <div key={toast.id} className={`rounded-xl border-l-4 p-4 shadow-xl ${color}`}>
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="font-semibold">{toast.title}</p>
                <p className="mt-1 text-sm opacity-80">{toast.body}</p>
              </div>
              <button className="rounded p-1 opacity-70 hover:bg-black/10 hover:opacity-100" onClick={() => onDismiss(toast.id)}>
                <X size={16} />
              </button>
            </div>
          </div>
        )
      })}
    </div>
  )
}
