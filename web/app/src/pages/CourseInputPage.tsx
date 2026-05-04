import { useRef, useState } from 'react'
import { useNavigate, useParams, Link } from 'react-router-dom'
import { useCourse, useAddMaterial, useAddYoutubeMaterial, useAddGithubMaterial, useAddPdfMaterial, useStartAttempt, useMaterials, useDeleteMaterial } from '@/hooks/useCourses'
import { ApiError } from '@/lib/api'
import { Icon } from '@/components/Icon'
import type { IconName } from '@/components/Icon'

const MATERIAL_TYPE_ICON: Record<string, IconName> = {
  PDF: 'pdf', YouTube: 'youtube', GitHub: 'github', Text: 'text',
}

function relativeTime(iso: string): string {
  const diff = Date.now() - new Date(iso).getTime()
  const minutes = Math.floor(diff / 60_000)
  if (minutes < 2) return 'just nu'
  if (minutes < 60) return `${minutes} min sedan`
  const hours = Math.floor(minutes / 60)
  if (hours < 24) return `${hours}h sedan`
  const days = Math.floor(hours / 24)
  return `${days} dag${days === 1 ? '' : 'ar'} sedan`
}

const MATERIAL_ERROR_MESSAGES: Record<string, string> = {
  NO_CAPTIONS:  'Videon saknar undertexter. Prova en video med CC aktiverat.',
  YOUTUBE_ERROR:'Kunde inte hämta videon. Kontrollera att den är publik.',
  NO_CONTENT:   'Repot saknar README eller Markdown-filer.',
  GITHUB_ERROR: 'Kunde inte hämta repot. Kontrollera att det är publikt (anonym rate limit: 60 req/h).',
  PDF_TOO_LARGE:'Filen är för stor (max 10 MB).',
  VALIDATION:   'Filen är inte en giltig PDF.',
  PDF_EMPTY:    'PDF:en innehöll ingen text att läsa.',
  PDF_ERROR:    'Kunde inte läsa PDF:en — den kan vara skadad.',
  AI_ERROR:     'AI-genereringen misslyckades. Försök igen.',
  NOT_FOUND:    'Kursen hittades inte.',
}

type TabId = 'pdf' | 'youtube' | 'github' | 'text'

const TABS: { id: TabId; label: string; icon: 'pdf' | 'youtube' | 'github' | 'text' }[] = [
  { id: 'pdf',     label: 'PDF',     icon: 'pdf' },
  { id: 'youtube', label: 'YouTube', icon: 'youtube' },
  { id: 'github',  label: 'GitHub',  icon: 'github' },
  { id: 'text',    label: 'Text',    icon: 'text' },
]

export default function CourseInputPage() {
  const { courseId } = useParams<{ courseId: string }>()
  const navigate = useNavigate()
  const { data: course, isLoading, error } = useCourse(courseId!)
  const addMaterial = useAddMaterial(courseId!)
  const addYoutubeMaterial = useAddYoutubeMaterial(courseId!)
  const addGithubMaterial = useAddGithubMaterial(courseId!)
  const addPdfMaterial = useAddPdfMaterial(courseId!)
  const startAttempt = useStartAttempt(courseId!)
  const { data: materials, isLoading: materialsLoading } = useMaterials(courseId!)
  const deleteMaterial = useDeleteMaterial(courseId!)
  const [deletingId, setDeletingId] = useState<string | null>(null)

  const [tab, setTab] = useState<TabId>('pdf')
  const [text, setText] = useState('')
  const [urlInput, setUrlInput] = useState('')
  const [pdfFile, setPdfFile] = useState<File | null>(null)
  const [addedQuizId, setAddedQuizId] = useState<string | null>(null)
  const [phase, setPhase] = useState<'idle' | 'adding' | 'done'>('idle')
  const [materialError, setMaterialError] = useState<string | null>(null)
  const [attemptError, setAttemptError] = useState<string | null>(null)
  const textareaRef = useRef<HTMLTextAreaElement>(null)
  const pdfInputRef = useRef<HTMLInputElement>(null)

  const words = text.trim() ? text.trim().split(/\s+/).length : 0
  const chars = text.length
  const estimatedQuestions = Math.max(0, Math.min(12, Math.floor(words / 40)))

  const addedQuiz = addedQuizId ? course?.quizzes?.find(q => q.id === addedQuizId) : null
  const addedCount = addedQuiz?.questionCount

  function resolveApiError(err: unknown): string {
    if (err instanceof ApiError) {
      return MATERIAL_ERROR_MESSAGES[err.code] ?? err.message
    }
    return err instanceof Error ? err.message : 'Något gick fel'
  }

  async function handleAdd(e: React.FormEvent) {
    e.preventDefault()
    setPhase('adding')
    setMaterialError(null)

    try {
      let result: { quizId: string }
      if (tab === 'pdf' && pdfFile) {
        result = await addPdfMaterial.mutateAsync({ file: pdfFile })
      } else if (tab === 'text') {
        result = await addMaterial.mutateAsync({ type: 'Text', content: text.trim() })
      } else if (tab === 'youtube') {
        result = await addYoutubeMaterial.mutateAsync({ youtubeUrl: urlInput.trim() })
      } else if (tab === 'github') {
        result = await addGithubMaterial.mutateAsync({ repoUrl: urlInput.trim() })
      } else {
        setPhase('idle')
        return
      }
      setAddedQuizId(result.quizId)
      setPhase('done')
    } catch (err) {
      setMaterialError(resolveApiError(err))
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

  async function handleDeleteMaterial(materialId: string, fileName: string) {
    if (!window.confirm(`Ta bort "${fileName}"? Frågor och tidigare quiz-svar tas bort.`)) return
    setDeletingId(materialId)
    try {
      await deleteMaterial.mutateAsync(materialId)
    } finally {
      setDeletingId(null)
    }
  }

  function handleReset() {
    setPhase('idle')
    setText('')
    setUrlInput('')
    setPdfFile(null)
    setAddedQuizId(null)
    setMaterialError(null)
    if (pdfInputRef.current) pdfInputRef.current.value = ''
  }

  const isAnyMutationPending =
    addMaterial.isPending || addYoutubeMaterial.isPending ||
    addGithubMaterial.isPending || addPdfMaterial.isPending

  const isAddDisabled = phase === 'adding' || isAnyMutationPending ||
    (tab === 'pdf' && !pdfFile) ||
    (tab === 'text' && words < 20) ||
    (tab === 'youtube' && !urlInput.trim()) ||
    (tab === 'github' && !urlInput.trim())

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
            Ladda upp en PDF, länka en YouTube-video eller GitHub-repo — vi genererar 6–12 frågor som du kan plugga på när du vill.
          </div>
        </div>
        <div className="page-head__actions">
          <Link to="/" className="btn btn--ghost">Avbryt</Link>
        </div>
      </header>

      <div className="input-form-wrap">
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
                  className={'tab' + (tab === t.id ? ' active' : '')}
                  onClick={() => { setTab(t.id); setMaterialError(null) }}
                >
                  <span className="tab__icon"><Icon name={t.icon} size={13} /></span>
                  {t.label}
                </button>
              ))}
            </div>
          </div>

          {/* Content input */}
          <form onSubmit={handleAdd}>
            <div className="field-block">
              <label className="field-label" htmlFor="material-input">
                {tab === 'pdf'     && 'PDF-fil'}
                {tab === 'youtube' && 'YouTube-länk'}
                {tab === 'github'  && 'GitHub-repo eller fil-URL'}
                {tab === 'text'    && 'Material'}
              </label>

              {tab === 'pdf' && (
                <>
                  <input
                    ref={pdfInputRef}
                    id="material-input"
                    type="file"
                    accept="application/pdf"
                    style={{ display: 'none' }}
                    disabled={phase === 'adding'}
                    onChange={e => {
                      const f = e.target.files?.[0] ?? null
                      setPdfFile(f)
                      setMaterialError(null)
                    }}
                  />
                  <button
                    type="button"
                    className={'drop-zone' + (pdfFile ? ' drop-zone--selected' : '')}
                    disabled={phase === 'adding'}
                    onClick={() => pdfInputRef.current?.click()}
                  >
                    <div className="drop-zone__icon">
                      <Icon name={pdfFile ? 'pdf' : 'upload'} size={18} />
                    </div>
                    {pdfFile ? (
                      <>
                        <div className="drop-zone__title">{pdfFile.name}</div>
                        <div className="drop-zone__sub">
                          {(pdfFile.size / 1024 / 1024).toFixed(1)} MB — klicka för att byta
                        </div>
                      </>
                    ) : (
                      <>
                        <div className="drop-zone__title">Klicka för att välja PDF</div>
                        <div className="drop-zone__sub">eller dra och släpp — max 10 MB</div>
                      </>
                    )}
                  </button>
                  <div className="field-help">Vi extraherar texten och genererar frågor från innehållet.</div>
                </>
              )}

              {tab === 'text' && (
                <>
                  <textarea
                    ref={textareaRef}
                    id="material-input"
                    className="textarea"
                    value={text}
                    onChange={e => setText(e.target.value)}
                    disabled={phase === 'adding'}
                    placeholder="Klistra in föreläsningsanteckningar, ett kapitel ur kursboken, eller skriv själv. Minst ~200 ord ger bäst frågor."
                  />
                  <div className="field-help">Stödjer Markdown och vanlig text. Längre material = fler frågor.</div>
                </>
              )}

              {(tab === 'youtube' || tab === 'github') && (
                <>
                  <input
                    id="material-input"
                    className="text-input"
                    value={urlInput}
                    onChange={e => setUrlInput(e.target.value)}
                    placeholder={tab === 'youtube' ? 'https://youtube.com/watch?v=...' : 'https://github.com/owner/repo'}
                    disabled={phase === 'adding'}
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

            {phase !== 'done' && (
              <div className="input-foot">
                <div className="input-foot__meta">
                  {tab === 'text' ? (
                    <>
                      <span><strong>{words}</strong> ord</span>
                      <span><strong>{chars}</strong> tecken</span>
                      <span>~ <strong>{estimatedQuestions}</strong> frågor</span>
                    </>
                  ) : (
                    <span>Materialet sparas i ditt kursbibliotek. Starta quiz när du är redo.</span>
                  )}
                </div>
                <button
                  type="submit"
                  className="btn btn--primary btn--lg"
                  disabled={isAddDisabled}
                >
                  {phase === 'adding'
                    ? <><span className="spinner" /> Lägger till...</>
                    : <><Icon name="plus" size={14} /> Lägg till material</>
                  }
                </button>
              </div>
            )}
          </form>

          {phase === 'adding' && (
            <p className="adding-progress" role="status">
              AI extraherar koncept och genererar frågor (10–30 sek)
            </p>
          )}

          {/* Success state — shown after material is added */}
          {phase === 'done' && (
            <div className="material-success">
              <div className="material-success__msg">
                {addedCount != null
                  ? <>{addedCount} {addedCount === 1 ? 'fråga tillagd' : 'frågor tillagda'} i kursen.</>
                  : <>Material tillagt — frågor genererades i kursen.</>
                }
              </div>
              {attemptError && <p className="error-msg" role="alert" style={{ marginBottom: 12 }}>{attemptError}</p>}
              <div className="material-success__actions">
                <button type="button" className="btn btn--secondary btn--lg" onClick={handleReset}>
                  Lägg till mer material
                </button>
                <button
                  type="button"
                  className="btn btn--primary btn--lg"
                  onClick={handleStartQuiz}
                  disabled={startAttempt.isPending}
                >
                  {startAttempt.isPending ? 'Startar...' : <><Icon name="play" size={14} /> Starta quiz nu</>}
                </button>
              </div>
            </div>
          )}
      </div>

      {/* Material i kursen */}
      <div className="materials-section">
        <div className="materials-section__head">
          <div className="materials-section__title">Material i kursen</div>
          {materials && materials.length > 0 && (
            <div className="materials-section__count">{materials.length} {materials.length === 1 ? 'källa' : 'källor'}</div>
          )}
        </div>

        {materialsLoading && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
            {[1, 2].map(i => <div key={i} className="loading-line" style={{ height: 56, borderRadius: 8 }} />)}
          </div>
        )}

        {!materialsLoading && (!materials || materials.length === 0) && (
          <div className="materials-empty">Inga material tillagda ännu.</div>
        )}

        {!materialsLoading && materials && materials.length > 0 && (
          <ul className="materials-list">
            {materials.map(m => (
              <li key={m.id} className="material-row">
                <span className="material-row__icon">
                  <Icon name={MATERIAL_TYPE_ICON[m.materialType] ?? 'text'} size={15} />
                </span>
                <span className="material-row__name">{m.fileName}</span>
                <span className="material-row__meta">
                  <span>{m.questionCount} frågor</span>
                  <span className="material-row__dot">·</span>
                  <span>{relativeTime(m.createdAt)}</span>
                </span>
                <button
                  className="material-row__delete"
                  title="Ta bort material"
                  disabled={deletingId === m.id}
                  onClick={() => handleDeleteMaterial(m.id, m.fileName)}
                  aria-label={`Ta bort ${m.fileName}`}
                >
                  {deletingId === m.id
                    ? <span className="spinner spinner--dark" style={{ width: 13, height: 13 }} />
                    : <Icon name="x" size={14} />}
                </button>
              </li>
            ))}
          </ul>
        )}
      </div>
    </div>
  )
}
