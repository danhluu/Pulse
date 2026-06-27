import { formatDistanceToNow } from 'date-fns'
import { useEffect, useState } from 'react'
import { getContacts, updateContactRole } from '../api/pulseApi'
import type { Contact, ContactRole } from '../types'

const roles: ContactRole[] = ['Other', 'Teammate', 'Client', 'Boss', 'VIP']
const sampleContacts: Contact[] = [
  { id: 'contact-1', name: 'Sample Boss', email: 'boss@example.com', role: 'Boss', messageCount: 12, lastContactAt: new Date(Date.now() - 35 * 60 * 1000).toISOString() },
  { id: 'contact-2', name: 'Maya Chen', email: 'maya@example.com', role: 'Client', messageCount: 8, lastContactAt: new Date(Date.now() - 2 * 60 * 60 * 1000).toISOString() },
  { id: 'contact-3', name: 'Ops Bot', email: 'ops@example.com', role: 'Teammate', messageCount: 23, lastContactAt: new Date(Date.now() - 24 * 60 * 60 * 1000).toISOString() },
]

export function ContactsPage() {
  const [contacts, setContacts] = useState<Contact[]>(sampleContacts)

  useEffect(() => {
    const load = async () => {
      try {
        setContacts(await getContacts())
      } catch {
        setContacts((current) => current)
      }
    }
    void load()
  }, [])

  const changeRole = async (id: string, role: ContactRole) => {
    setContacts((current) => current.map((contact) => contact.id === id ? { ...contact, role } : contact))
    try {
      const updated = await updateContactRole(id, role)
      setContacts((current) => current.map((contact) => contact.id === id ? updated : contact))
    } catch {
      setContacts((current) => current)
    }
  }

  return (
    <div className="min-h-screen bg-slate-100 p-8 dark:bg-slate-950">
      <div className="mb-6">
        <h2 className="text-2xl font-bold">Contacts</h2>
        <p className="text-sm text-slate-500">Prioritize important people and keep role metadata current.</p>
      </div>
      <div className="overflow-hidden rounded-2xl bg-white shadow-sm ring-1 ring-slate-200 dark:bg-slate-900 dark:ring-slate-800">
        <table className="w-full text-left text-sm">
          <thead className="bg-slate-50 text-xs uppercase tracking-wide text-slate-500 dark:bg-slate-800">
            <tr>
              <th className="px-5 py-4">Name</th>
              <th className="px-5 py-4">Email</th>
              <th className="px-5 py-4">Role</th>
              <th className="px-5 py-4">Messages</th>
              <th className="px-5 py-4">Last contact</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100 dark:divide-slate-800">
            {contacts.map((contact) => {
              const important = contact.role === 'Boss' || contact.role === 'VIP'
              return (
                <tr key={contact.id} className={important ? 'bg-yellow-50 dark:bg-yellow-950/20' : ''}>
                  <td className="px-5 py-4 font-semibold">{contact.name}</td>
                  <td className="px-5 py-4 text-slate-500">{contact.email}</td>
                  <td className="px-5 py-4">
                    <select value={contact.role} onChange={(event) => void changeRole(contact.id, event.target.value as ContactRole)} className="rounded-lg border border-slate-300 bg-white px-3 py-2 dark:border-slate-700 dark:bg-slate-950">
                      {roles.map((role) => <option key={role}>{role}</option>)}
                    </select>
                  </td>
                  <td className="px-5 py-4">{contact.messageCount}</td>
                  <td className="px-5 py-4 text-slate-500">{contact.lastContactAt ? formatDistanceToNow(new Date(contact.lastContactAt), { addSuffix: true }) : 'Never'}</td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
    </div>
  )
}
