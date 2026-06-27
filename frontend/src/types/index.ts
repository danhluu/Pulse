export type Source = 'Gmail' | 'Slack' | 'Telegram'
export type Priority = 'Low' | 'Medium' | 'High' | 'Critical'
export type MessageType = 'Unknown' | 'ActionRequired' | 'FYI' | 'MentionOnly' | 'WaitingForReply' | 'Deadline'
export type ContactRole = 'Other' | 'Teammate' | 'Client' | 'Boss' | 'VIP'

export interface AnalysisResult {
  isMentioned: boolean
  isActionRequired: boolean
  isFYI: boolean
  isWaitingForReply: boolean
  hasRisk: boolean
  deadline: string | null
  priority: Priority
  messageType: MessageType
  summary: string
  suggestedAction: string | null
  relevanceScore: number
}

export interface Message {
  id: string
  source: Source
  subject: string
  body?: string
  senderName: string
  senderEmail: string
  channelOrThread: string
  receivedAt: string
  isProcessed: boolean
  analysis: AnalysisResult | null
}

export interface ActionTask {
  id: string
  title: string
  description: string | null
  priority: Priority
  deadline: string | null
  isCompleted: boolean
  createdAt: string
  sourceMessage: Message | null
}

export interface Contact {
  id: string
  name: string
  email: string
  role: ContactRole
  messageCount: number
  lastContactAt: string | null
}

export interface ConnectorStatusResponse {
  gmail: {
    connected: boolean
    lastSync: string | null
    messageCount: number
  }
  slack: {
    connected: boolean
    workspace: string | null
    channelCount: number
    messageCount: number
  }
}

export interface ToastMessage {
  id: string
  title: string
  body: string
  tone: 'normal' | 'high' | 'critical'
}
