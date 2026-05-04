import { useRef, useState } from 'react'
import { useNavigate, useParams, Link } from 'react-router-dom'
import { useCourse, useAddMaterial, useStartAttempt } from '@/hooks/useCourses'
import { ApiError } from '@/lib/api'
import { Icon } from '@/components/Icon'

type TabId = 'text' | 'pdf' | 'youtube' | 'github'

const TABS: { id: TabId; label: string; icon: 'text' | 'pdf' | 'youtube' | 'github'; disabled?: boolean }[] = [
  { id: 'text',    label: 'Text',    icon: 'text' },
  { id: 'pdf',     label: 'PDF',     icon: 'pdf',     disabled: true },
  { id: 'youtube', label: 'YouTube', icon: 'youtube' },
  { id: 'github',  label: 'GitHub',  icon: 'github' },
]

export default function CourseInputPage() {
  const { courseId } = useParams<{ courseId: string }>()
  const navigate = useNavigate()
  const { data: course, isLoading, error } = useCourse(courseId!)
  const addMaterial = useAddMaterial(courseId!)
  const startAttempt = useStartAttempt(courseId!)

  const [tab, setTab] = useState<TabId>('text')
  const [text, setText] = useState('')
  const [urlInput, setUrlInput] = useState('')
  const [phase, setPhase] = useState<'idle' | 'generating' | 'done'>('idle')
  const [materialError, setMaterialError] = useState<string | null>(null)
  const [attemptError, setAttemptError] = useState<string | null>(null)
  const textareaRef = useRef<HTMLTextAreaElement>(null)

  const words = text.trim() ? text.trim().split(/\s+/).length : 0
  const chars = text.length
  const estimatedQuestions = Math.max(0, Math.min(12, Math.floor(words / 40)))

  async function handleGenerate(e: React.FormEvent) {
    e.preventDefault()
    setPhase('generating')
    setMaterialError(null)

    let content = ''
    if (tab === 'text') content = text.trim()
    else if (tab === 'youtube' || tab === 'github') content = urlInput.trim()

    try {
      await addMaterial.mutateAsync({ type: 'Text', content })
      setPhase('done')
    } catch (err) {
      setMaterialError(err instanceof Error ? err.message : 'Något gick fel')
      setPhase('idle')
    }
  }

  async function handleStartQuiz() {
    setAttemptError(null)
    try {
      const attempt = await startAttempt.mutateAsync()
      navigate(`/attempts/${attempt.id}`)
    } catch (err) {
      setAttemptError(err instanceof Error ? err.message : 'Kunde inte starta quiz')
    }
  }

  const isGenerateDisabled = phase === 'generating' ||
    (tab === 'text' && words < 20) ||
    (tab === 'youtube' && !urlInput.trim()) ||
    (tab === 'github' && !urlInput.trim()) ||
    tab === 'pdf'

  if (isLoading) return (
    <div className="page">
      <div style={{ display: 'flex', flexDirection: 'column', gap: 16, paddingTop: 40 }}>
        <div className="loading-line" style={{ width: 200, height: 20 }} />
        <div className="loading-line" style={{ width: 320, height: 42 }} />
        <div className="loading-line" style={{ height: 320, borderRadius: 10, marginTop: 24 }} />
      </div>
    </div>
  )

  if (error) {
    const is404 = error instanceof ApiError && error.status === 404
    return (
      <div className="page">
        <div className="state-card" role="alert" style={{ marginTop: 60 }}>
          <div className="state-card__title">
            {is404 ? 'Kursen hittades inte' : 'Kunde inte ladda kursen'}
          </div>
          <div className="state-card__body">
            {is404
              ? 'URL:en stämmer inte — kursen kan ha tagits bort.'
              : 'Kontrollera att backend kör och försök igen.'}
          </div>
          <Link to="/" style={{ display: 'inline-block', marginTop: 20, color: 'var(--oxblood)', fontSize: 14, fontWeight: 600 }}>
            ← Tillbaka till kurser
          </Link>
        </div>
      </div>
    )
  }

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">
            <Link to="/" style={{ color: 'var(--ink-2)' }}>Mina kurser</Link>
            <span className="sep">/</span>
            {course?.name}
            <span className="sep">/</span>
            Lägg till material
          </div>
          <h1 className="page-head__title">Lägg till material</h1>
          <div className="page-head__sub">
            Klistra in text, länka en YouTube-video eller GitHub-repo — vi gör 6–12 frågor.
          </div>
        </div>
        <div className="page-head__actions">
          <Link to="/" className="btn btn--ghost">Avbryt</Link>
        </div>
      </header>

      <div className="input-layout">
        {/* Left: input form */}
        <div>
          {/* Course display */}
          <div className="field-block">
            <label className="field-label">Kurs</label>
            <div className="field-display">{course?.name}</div>
          </div>

          {/* Source tabs */}
          <div className="field-block">
            <label className="field-label">Källtyp</label>
            <div className="tabs" role="tablist">
              {TABS.map(t => (
                <button
                  key={t.id}
                  role="tab"
                  aria-selected={tab === t.id}
                  disabled={t.disabled}
                  className={'tab' + (tab === t.id ? ' active' : '')}
                  onClick={() => !t.disabled && setTab(t.id)}
                  title={t.disabled ? 'Kommer snart' : undefined}
                >
                  <span className="tab__icon"><Icon name={t.icon} size={13} /></span>
                  {t.label}
                </button>
              ))}
            </div>
          </div>

          {/* Content input */}
          <form onSubmit={handleGenerate}>
            <div className="field-block">
              <label className="field-label" htmlFor="material-input">
                {tab === 'text'    && 'Material'}
                {tab === 'pdf'     && 'PDF-fil'}
                {tab === 'youtube' && 'YouTube-länk'}
                {tab === 'github'  && 'GitHub-repo eller fil-URL'}
              </label>

              {tab === 'text' && (
                <>
                  <textarea
                    ref={textareaRef}
                    id="material-input"
                    className="textarea"
                    value={text}
                    onChange={e => setText(e.target.value)}
                    disabled={phase === 'generating'}
                    placeholder="Klistra in föreläsningsanteckningar, ett kapitel ur kursboken, eller skriv själv. Minst ~200 ord ger bäst frågor."
                  />
                  <div className="field-help">Stödjer Markdown och vanlig text. Längre material = fler frågor.</div>
                </>
              )}

              {tab === 'pdf' && (
                <div className="drop-zone">
                  <div className="drop-zone__icon"><Icon name="upload" size={18} /></div>
                  <div className="drop-zone__title">Dra och släpp PDF här</div>
                  <div className="drop-zone__sub">eller klicka för att välja fil — max 25 MB</div>
                  <div className="drop-zone__badge">Kommer snart</div>
                </div>
              )}

              {(tab === 'youtube' || tab === 'github') && (
                <>
                  <input
                    id="material-input"
                    className="text-input"
                    value={urlInput}
                    onChange={e => setUrlInput(e.target.value)}
                    placeholder={tab === 'youtube' ? 'https://youtube.com/watch?v=...' : 'https://github.com/owner/repo'}
                    disabled={phase === 'generating'}
                  />
                  <div className="field-help">
                    {tab === 'youtube'
                      ? 'Vi transkriberar videon och bygger frågor från innehållet.'
                      : 'Vi läser README + valda filer och genererar tekniska frågor.'}
                  </div>
                </>
              )}
            </div>

            {materialError && <p className="error-msg" role="alert">{materialError}</p>}

            <div className="input-foot">
              <div className="input-foot__meta">
                {tab === 'text' ? (
                  <>
                    <span><strong>{words}</strong> ord</span>
                    <span><strong>{chars}</strong> tecken</span>
                    <span>~ <strong>{estimatedQuestions}</strong> frågor</span>
                  </>
                ) : <span>Tillagt material genererar 6–12 nya frågor</span>}
              </div>
              <div style={{ display: 'flex', gap: 8 }}>
                {phase === 'done' && (
                  <button
                    type="button"
                    className="btn btn--secondary"
                    onClick={() => { setPhase('idle'); setText(''); setUrlInput('') }}
                  >
                    Lägg till mer
                  </button>
                )}
                <button
                  type="submit"
                  className="btn btn--primary btn--lg"
                  disabled={isGenerateDisabled}
                >
                  {phase === 'generating' ? (
                    <>Genererar...</>
                  ) : phase === 'done' ? (
                    <><Icon name="play" size={14} /> Starta quiz</>
                  ) : (
                    <><Icon name="sparkle" size={14} /> Generera quiz</>
                  )}
                </button>
              </div>
            </div>
          </form>

          {/* After generation — show start quiz */}
          {phase === 'done' && (
            <div style={{ marginTop: 20 }}>
              {attemptError && <p className="error-msg" role="alert">{attemptError}</p>}
              <button
                className="btn btn--primary btn--lg"
                onClick={handleStartQuiz}
                disabled={startAttempt.isPending}
              >
                {startAttempt.isPending ? 'Startar...' : <><Icon name="play" size={14} /> Starta quiz nu</>}
              </button>
            </div>
          )}
        </div>

        {/* Right: existing questions panel */}
        <aside>
          <div className="panel">
            <div className="panel__head">
              <span className="panel__title">Befintliga frågor</span>
              <span className="panel__count">{course?.questionCount ?? 0}</span>
            </div>
            <div className="panel__body">
              {(course?.questionCount ?? 0) === 0 ? (
                <div className="panel__empty">
                  Inga frågor ännu. Lägg till material för att generera frågor.
                </div>
              ) : (
                course?.quizzes?.map((quiz, i) => (
                  <div key={quiz.id} className="q-item">
                    <div className="q-item__body">
                      Quiz {i + 1} — {quiz.questionCount} {quiz.questionCount === 1 ? 'fråga' : 'frågor'}
                    </div>
                    <div className="q-item__tag">
                      {new Date(quiz.generatedAt).toLocaleDateString('sv-SE', { month: 'short', day: 'numeric' })}
                    </div>
                  </div>
                ))
              )}
            </div>
          </div>

          {(course?.questionCount ?? 0) > 0 && phase !== 'done' && (
            <div style={{ marginTop: 16 }}>
              {attemptError && <p className="error-msg" role="alert">{attemptError}</p>}
              <button
                className="btn btn--primary"
                style={{ width: '100%' }}
                onClick={handleStartQuiz}
                disabled={startAttempt.isPending}
              >
                {startAttempt.isPending ? 'Startar...' : <><Icon name="play" size={14} /> Starta quiz</>}
              </button>
            </div>
          )}
        </aside>
      </div>
    </div>
  )
}
