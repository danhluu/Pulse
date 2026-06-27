import { format, isPast } from 'date-fns'
import { Plus } from 'lucide-react'
import { useState } from 'react'
import { PriorityBadge, SourceBadge } from '../components/badges'
import type { ActionTask, Priority } from '../types'

export function TasksPage({ tasks, onComplete, onAddTask }: { tasks: ActionTask[]; onComplete: (id: string) => void; onAddTask: (payload: { title: string; priority: Priority; deadline: string | null }) => void }) {
  const [showModal, setShowModal] = useState(false)
  const [title, setTitle] = useState('')
  const [priority, setPriority] = useState<Priority>('Medium')
  const [deadline, setDeadline] = useState('')
  const todo = tasks.filter((task) => !task.isCompleted)
  const inProgress: ActionTask[] = []
  const done = tasks.filter((task) => task.isCompleted)

  const submit = () => {
    if (!title.trim()) return
    onAddTask({ title: title.trim(), priority, deadline: deadline || null })
    setTitle('')
    setPriority('Medium')
    setDeadline('')
    setShowModal(false)
  }

  const columns = [{ title: 'Todo', data: todo }, { title: 'In Progress', data: inProgress }, { title: 'Done', data: done }]

  return (
    <div className="min-h-screen bg-slate-100 p-8 dark:bg-slate-950">
      <div className="mb-6 flex items-center justify-between"><div><h2 className="text-2xl font-bold">Tasks</h2><p className="text-sm text-slate-500">Track follow-ups created from your work messages.</p></div><button onClick={() => setShowModal(true)} className="flex items-center gap-2 rounded-xl bg-blue-600 px-4 py-2 font-semibold text-white shadow-sm hover:bg-blue-700"><Plus size={18} />Add task manually</button></div>
      <div className="grid gap-5 lg:grid-cols-3">
        {columns.map((column) => (
          <section key={column.title} className="rounded-2xl bg-white p-4 shadow-sm ring-1 ring-slate-200 dark:bg-slate-900 dark:ring-slate-800">
            <h3 className="mb-4 font-bold">{column.title} <span className="text-sm text-slate-400">{column.data.length}</span></h3>
            <div className="space-y-3">
              {column.data.map((task) => {
                const overdue = !!task.deadline && isPast(new Date(task.deadline)) && !task.isCompleted
                return (
                  <article key={task.id} className="rounded-xl border border-slate-200 bg-slate-50 p-4 dark:border-slate-800 dark:bg-slate-950">
                    <div className="flex items-start justify-between gap-3"><h4 className="font-semibold">{task.title}</h4><PriorityBadge priority={task.priority} /></div>
                    {task.description && <p className="mt-2 text-sm text-slate-500">{task.description}</p>}
                    {task.deadline && <p className={`mt-3 text-sm ${overdue ? 'font-semibold text-red-600' : 'text-slate-500'}`}>Deadline: {format(new Date(task.deadline), 'PPp')}</p>}
                    {task.sourceMessage && <div className="mt-3 flex items-center gap-2 text-xs text-slate-500"><SourceBadge source={task.sourceMessage.source} />{task.sourceMessage.subject}</div>}
                    {!task.isCompleted && <button onClick={() => onComplete(task.id)} className="mt-4 rounded-lg bg-sidebar px-3 py-2 text-sm font-semibold text-white hover:bg-slate-800">Mark complete</button>}
                  </article>
                )
              })}
              {!column.data.length && <div className="rounded-xl border border-dashed border-slate-300 p-8 text-center text-sm text-slate-500 dark:border-slate-700">No tasks</div>}
            </div>
          </section>
        ))}
      </div>
      {showModal && <div className="fixed inset-0 z-40 grid place-items-center bg-black/40 p-4"><div className="w-full max-w-md rounded-2xl bg-white p-6 shadow-2xl dark:bg-slate-900"><h3 className="text-lg font-bold">Add task manually</h3><input value={title} onChange={(event) => setTitle(event.target.value)} placeholder="Task title" className="mt-4 w-full rounded-xl border border-slate-300 bg-white px-4 py-3 dark:border-slate-700 dark:bg-slate-950" /><select value={priority} onChange={(event) => setPriority(event.target.value as Priority)} className="mt-3 w-full rounded-xl border border-slate-300 bg-white px-4 py-3 dark:border-slate-700 dark:bg-slate-950"><option>Low</option><option>Medium</option><option>High</option><option>Critical</option></select><input value={deadline} onChange={(event) => setDeadline(event.target.value)} type="datetime-local" className="mt-3 w-full rounded-xl border border-slate-300 bg-white px-4 py-3 dark:border-slate-700 dark:bg-slate-950" /><div className="mt-5 flex justify-end gap-3"><button onClick={() => setShowModal(false)} className="rounded-xl px-4 py-2 font-semibold text-slate-600 hover:bg-slate-100 dark:text-slate-300 dark:hover:bg-slate-800">Cancel</button><button onClick={submit} className="rounded-xl bg-blue-600 px-4 py-2 font-semibold text-white hover:bg-blue-700">Add task</button></div></div></div>}
    </div>
  )
}
