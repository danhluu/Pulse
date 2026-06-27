export function SettingsPage() {
  return (
    <div className="min-h-screen bg-transparent p-8">
      <div className="max-w-5xl space-y-6">
        <div className="rounded-[28px] border border-slate-200/70 bg-white/90 p-8 shadow-[0_24px_60px_rgba(15,23,42,0.08)] backdrop-blur">
          <p className="text-sm font-semibold uppercase tracking-[0.24em] text-blue-600">Workspace</p>
          <h2 className="mt-3 text-3xl font-semibold tracking-tight text-slate-950">Settings and connector setup</h2>
          <p className="mt-3 max-w-2xl text-sm leading-6 text-slate-600">
            Pulse runs locally and reads connector credentials from the backend configuration. This page is a quick reference for the current developer setup while the full settings editor is still on the roadmap.
          </p>
        </div>

        <div className="grid gap-4 lg:grid-cols-[1.2fr_0.8fr]">
          <div className="rounded-[28px] border border-slate-200/70 bg-white/90 p-6 shadow-[0_24px_60px_rgba(15,23,42,0.08)] backdrop-blur">
            <h3 className="text-lg font-semibold text-slate-950">Runtime endpoints</h3>
            <div className="mt-5 grid gap-4 sm:grid-cols-2">
              <div className="rounded-2xl bg-slate-50 p-5 ring-1 ring-slate-200/70">
                <h4 className="font-semibold text-slate-900">API Base URL</h4>
                <p className="mt-2 text-sm text-slate-500">
                  <code className="rounded bg-white px-1.5 py-0.5 text-slate-700">/api</code>
                  {' '}via Vite proxy to{' '}
                  <code className="rounded bg-white px-1.5 py-0.5 text-slate-700">http://localhost:5080</code>
                </p>
              </div>
              <div className="rounded-2xl bg-slate-50 p-5 ring-1 ring-slate-200/70">
                <h4 className="font-semibold text-slate-900">Realtime Hub</h4>
                <p className="mt-2 text-sm text-slate-500">
                  <code className="rounded bg-white px-1.5 py-0.5 text-slate-700">http://localhost:5080/hubs/pulse</code>
                </p>
              </div>
            </div>
          </div>

          <div className="rounded-[28px] border border-slate-200/70 bg-slate-950 p-6 text-slate-100 shadow-[0_24px_60px_rgba(15,23,42,0.18)]">
            <h3 className="text-lg font-semibold">What belongs here next</h3>
            <ul className="mt-4 space-y-3 text-sm leading-6 text-slate-300">
              <li>Connector credential validation with inline status checks</li>
              <li>Per-user notification preferences and quiet hours</li>
              <li>Prompt and model controls for summary style and action extraction</li>
              <li>Local cache and retention controls for hackathon demo data</li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  )
}
