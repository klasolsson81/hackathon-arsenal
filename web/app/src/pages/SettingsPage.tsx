import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api } from '@/lib/api'
import { Icon } from '@/components/Icon'

export default function SettingsPage() {
  const navigate = useNavigate()
  const [resetting, setResetting] = useState(false)
  const [resetDone, setResetDone] = useState(false)
  const [resetError, setResetError] = useState<string | null>(null)

  async function handleReset() {
    if (!window.confirm('Detta tar bort ALLA kurser och material. Är du säker?')) return
    setResetting(true)
    setResetError(null)
    setResetDone(false)
    try {
      await api('/demo/reset', { method: 'POST' })
      setResetDone(true)
      setTimeout(() => navigate('/'), 1500)
    } catch (err) {
      setResetError(err instanceof Error ? err.message : 'Kunde inte återställa databasen')
    } finally {
      setResetting(false)
    }
  }

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">Konto <span className="sep">/</span> Inställningar</div>
          <h1 className="page-head__title">Inställningar</h1>
        </div>
      </header>

      <div className="settings-section">
        <div className="settings-section__title">Utvecklarverktyg</div>
        <div className="settings-card">
          <div className="settings-card__body">
            <div className="settings-card__label">Rensa allt</div>
            <p className="settings-card__desc">
              Tar bort alla kurser, material och frågor och återställer seed-data. Används för demo-reset.
            </p>
            {resetDone && (
              <p className="settings-feedback settings-feedback--ok" role="status">
                <Icon name="check" size={13} /> Återställt. Omdirigerar...
              </p>
            )}
            {resetError && (
              <p className="settings-feedback settings-feedback--err" role="alert">
                {resetError}
              </p>
            )}
          </div>
          <div className="settings-card__action">
            <button
              className="btn btn--danger"
              onClick={handleReset}
              disabled={resetting || resetDone}
            >
              {resetting ? <><span className="spinner spinner--dark" /> Återställer...</> : 'Rensa allt'}
            </button>
          </div>
        </div>
      </div>
    </div>
  )
}
