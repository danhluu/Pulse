import { useCallback, useEffect, useMemo, useState } from 'react'
import { Layout } from './components/Layout'
import { Toast } from './components/Toast'
import { useMessages } from './hooks/useMessages'
import { useSignalR } from './hooks/useSignalR'
import { useTasks } from './hooks/useTasks'
import { ContactsPage } from './pages/ContactsPage'
import { InboxPage } from './pages/InboxPage'
import { SettingsPage } from './pages/SettingsPage'
import { TasksPage } from './pages/TasksPage'
import type { ActionTask, Message, Priority, ToastMessage } from './types'

type Page = 'inbox' | 'tasks' | 'contacts' | 'settings'

function App() {
  const [page, setPage] = useState<Page>('inbox')
  const [toasts, setToasts] = useState<ToastMessage[]>([])
  const { messages, setMessages } = useMessages()
  const { tasks, setTasks, addTask, markComplete } = useTasks()

  const unreadCount = useMemo(() => messages.filter((message) => !message.isProcessed).length, [messages])

  const addToast = useCallback((toast: ToastMessage) => {
    setToasts((current) => [toast, ...current])
  }, [])

  const dismissToast = useCallback((id: string) => {
    setToasts((current) => current.filter((toast) => toast.id !== id))
  }, [])

  const handleNewMessage = useCallback((message: Message) => {
    setMessages((current) => [message, ...current.filter((item) => item.id !== message.id)])
  }, [setMessages])

  const handleAnalysisComplete = useCallback((message: Message) => {
    setMessages((current) => current.map((item) => item.id === message.id ? { ...item, analysis: message.analysis, isProcessed: message.isProcessed } : item))
  }, [setMessages])

  const handleNewTask = useCallback((task: ActionTask) => {
    setTasks((current) => [task, ...current.filter((item) => item.id !== task.id)])
  }, [setTasks])

  const markMessageReviewed = useCallback((id: string) => {
    setMessages((current) => current.map((message) => message.id === id ? { ...message, isProcessed: true } : message))
  }, [setMessages])

  const createTaskFromMessage = useCallback((message: Message) => {
    const taskTitle = message.analysis?.suggestedAction || `Follow up: ${message.subject}`
    const taskPriority = message.analysis?.priority || 'Medium'
    const taskDeadline = message.analysis?.deadline || null

    void addTask({
      title: taskTitle,
      priority: taskPriority as Priority,
      deadline: taskDeadline,
    })

    addToast({
      id: crypto.randomUUID(),
      title: 'Task created',
      body: `Added a follow-up task for "${message.subject}".`,
      tone: taskPriority === 'Critical' ? 'critical' : taskPriority === 'High' ? 'high' : 'normal',
    })
  }, [addTask, addToast])

  useSignalR({ onNewMessage: handleNewMessage, onAnalysisComplete: handleAnalysisComplete, onNewTask: handleNewTask, onToast: addToast })

  useEffect(() => {
    if (!toasts.length) return
    const timer = window.setTimeout(() => {
      setToasts((current) => current.slice(0, -1))
    }, 5000)
    return () => window.clearTimeout(timer)
  }, [toasts])

  return (
      <Layout activePage={page} onPageChange={setPage} unreadCount={unreadCount}>
      {page === 'inbox' && (
        <InboxPage
          messages={messages}
          tasks={tasks}
          onCreateTask={createTaskFromMessage}
          onMarkReviewed={markMessageReviewed}
        />
      )}
      {page === 'tasks' && <TasksPage tasks={tasks} onComplete={markComplete} onAddTask={addTask} />}
      {page === 'contacts' && <ContactsPage />}
      {page === 'settings' && <SettingsPage />}
      <Toast toasts={toasts} onDismiss={dismissToast} />
    </Layout>
  )
}

export default App
