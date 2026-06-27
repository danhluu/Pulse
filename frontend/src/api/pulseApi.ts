import { api } from './client'
import type { ActionTask, ConnectorStatusResponse, Contact, ContactRole, Message, Priority } from '../types'

export async function getMessages() {
  const { data } = await api.get<Message[]>('/messages')
  return data
}

export async function getTasks() {
  const { data } = await api.get<ActionTask[]>('/tasks')
  return data
}

export async function createTask(payload: { title: string; priority: Priority; deadline: string | null }) {
  const { data } = await api.post<ActionTask>('/tasks', payload)
  return data
}

export async function completeTask(id: string) {
  const { data } = await api.patch<ActionTask>(`/tasks/${id}/complete`)
  return data
}

export async function getContacts() {
  const { data } = await api.get<Contact[]>('/contacts')
  return data
}

export async function updateContactRole(id: string, role: ContactRole) {
  const { data } = await api.patch<Contact>(`/contacts/${id}/role`, { role })
  return data
}

export async function getConnectorStatus() {
  const { data } = await api.get<ConnectorStatusResponse>('/connectors/status')
  return data
}
