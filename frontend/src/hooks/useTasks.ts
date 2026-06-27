import { useCallback, useEffect, useState } from 'react'
import { completeTask, createTask, getTasks } from '../api/pulseApi'
import type { ActionTask, Priority } from '../types'

const sampleTasks: ActionTask[] = [
  {
    id: 'task-1',
    title: 'Approve client launch notes',
    description: 'Review final notes and reply to Maya.',
    priority: 'Critical',
    deadline: new Date(Date.now() + 3 * 60 * 60 * 1000).toISOString(),
    isCompleted: false,
    createdAt: new Date().toISOString(),
    sourceMessage: null,
  },
]

export function useTasks() {
  const [tasks, setTasks] = useState<ActionTask[]>(sampleTasks)
  const [isLoading, setIsLoading] = useState(false)

  const refresh = useCallback(async () => {
    setIsLoading(true)
    try {
      setTasks(await getTasks())
    } catch {
      setTasks((current) => current)
    } finally {
      setIsLoading(false)
    }
  }, [])

  const addTask = useCallback(async (payload: { title: string; priority: Priority; deadline: string | null }) => {
    try {
      const task = await createTask(payload)
      setTasks((current) => [task, ...current])
    } catch {
      const task: ActionTask = {
        id: crypto.randomUUID(),
        title: payload.title,
        description: null,
        priority: payload.priority,
        deadline: payload.deadline,
        isCompleted: false,
        createdAt: new Date().toISOString(),
        sourceMessage: null,
      }
      setTasks((current) => [task, ...current])
    }
  }, [])

  const markComplete = useCallback(async (id: string) => {
    try {
      const updated = await completeTask(id)
      setTasks((current) => current.map((task) => (task.id === id ? updated : task)))
    } catch {
      setTasks((current) => current.map((task) => (task.id === id ? { ...task, isCompleted: true } : task)))
    }
  }, [])

  useEffect(() => {
    void refresh()
  }, [refresh])

  return { tasks, setTasks, isLoading, addTask, markComplete, refresh }
}
