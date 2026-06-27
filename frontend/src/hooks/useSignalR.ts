import { useEffect, useRef } from 'react'
import { HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr'
import type { ActionTask, Message, ToastMessage } from '../types'

type Options = {
  onNewMessage: (message: Message) => void
  onAnalysisComplete: (message: Message) => void
  onNewTask: (task: ActionTask) => void
  onToast: (toast: ToastMessage) => void
}

function toastForMessage(message: Message): ToastMessage {
  const priority = message.analysis?.priority
  const action = message.analysis?.isActionRequired
  return {
    id: crypto.randomUUID(),
    title: `New ${message.source} message`,
    body: `${message.senderName}: ${message.subject}`,
    tone: priority === 'Critical' || action ? 'critical' : priority === 'High' ? 'high' : 'normal',
  }
}

export function useSignalR({ onNewMessage, onAnalysisComplete, onNewTask, onToast }: Options) {
  const started = useRef(false)

  useEffect(() => {
    if (started.current) {
      return
    }

    started.current = true
    const connection = new HubConnectionBuilder()
      .withUrl('http://localhost:5000/hubs/pulse')
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Information)
      .build()

    const handleNewMessage = (message: Message) => {
      onNewMessage(message)
      onToast(toastForMessage(message))
    }

    connection.on('NewMessage', handleNewMessage)
    connection.on('new_message', handleNewMessage)
    connection.on('AnalysisComplete', onAnalysisComplete)
    connection.on('analysis_complete', onAnalysisComplete)
    connection.on('NewTask', onNewTask)
    connection.on('new_task', onNewTask)
    connection.onreconnected(() => {
      void connection.invoke('SubscribeToUpdates')
    })

    const start = async () => {
      try {
        await connection.start()
        await connection.invoke('SubscribeToUpdates')
      } catch {
        setTimeout(() => {
          if (connection.state === HubConnectionState.Disconnected) {
            void start()
          }
        }, 3000)
      }
    }

    void start()

    return () => {
      started.current = false
      void connection.stop()
    }
  }, [onAnalysisComplete, onNewMessage, onNewTask, onToast])
}
