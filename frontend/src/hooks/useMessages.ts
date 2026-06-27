import { useCallback, useEffect, useState } from 'react'
import { getMessages } from '../api/pulseApi'
import type { Message } from '../types'

const sampleMessages: Message[] = [
  {
    id: 'sample-1',
    source: 'Gmail',
    subject: 'Client approval needed today',
    body: 'Can you review the final launch notes and confirm approval before 5 PM?',
    senderName: 'Maya Chen',
    senderEmail: 'maya@example.com',
    channelOrThread: 'Product launch',
    receivedAt: new Date(Date.now() - 12 * 60 * 1000).toISOString(),
    isProcessed: false,
    analysis: {
      isMentioned: true,
      isActionRequired: true,
      isFYI: false,
      isWaitingForReply: true,
      hasRisk: true,
      deadline: 'today before 5 PM',
      priority: 'Critical',
      messageType: 'ActionRequired',
      summary: 'Maya needs approval on launch notes before 5 PM. Missing this could delay the client launch.',
      suggestedAction: 'Review the launch notes and reply with approval or requested changes.',
      relevanceScore: 0.96,
    },
  },
  {
    id: 'sample-2',
    source: 'Slack',
    subject: 'Daily standup notes',
    body: 'FYI, the infra migration window moved to tomorrow morning. No action needed unless you own deployment checks.',
    senderName: 'Ops Bot',
    senderEmail: 'ops@example.com',
    channelOrThread: '#engineering',
    receivedAt: new Date(Date.now() - 64 * 60 * 1000).toISOString(),
    isProcessed: true,
    analysis: {
      isMentioned: false,
      isActionRequired: false,
      isFYI: true,
      isWaitingForReply: false,
      hasRisk: false,
      deadline: 'tomorrow morning',
      priority: 'Low',
      messageType: 'FYI',
      summary: 'The infra migration window has moved to tomorrow morning. This is informational unless you own deployment checks.',
      suggestedAction: null,
      relevanceScore: 0.32,
    },
  },
]

export function useMessages() {
  const [messages, setMessages] = useState<Message[]>(sampleMessages)
  const [isLoading, setIsLoading] = useState(false)

  const refresh = useCallback(async () => {
    setIsLoading(true)
    try {
      const data = await getMessages()
      setMessages(data)
    } catch {
      setMessages((current) => current)
    } finally {
      setIsLoading(false)
    }
  }, [])

  useEffect(() => {
    void refresh()
  }, [refresh])

  return { messages, setMessages, isLoading, refresh }
}
