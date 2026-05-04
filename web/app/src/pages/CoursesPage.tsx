import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { useCourses, useCreateCourse } from '@/hooks/useCourses'
import { Icon } from '@/components/Icon'

export default function CoursesPage() {
  const { data: courses, isLoading, error } = useCourses()
  const createCourse = useCreateCourse()
  const navigate = useNavigate() // used for post-create redirect

  const [creating, setCreating] = useState(false)
  const [newName, setNewName] = useState('')
  const [createError, setCreateError] = useState<string | null>(null)

  const totalQuestions = courses?.reduce((s, c) => s + c.questionCount, 0) ?? 0
  const avgMastery = courses?.length
    ? Math.round(courses.reduce((s, c) => s + c.masteryPercentage, 0) / courses.length)
    : 0
  const readyCount = courses?.filter(c => c.masteryPercentage >= 85).length ?? 0

  async function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    if (!newName.trim()) return
    setCreateError(null)
    try {
      const res = await createCourse.mutateAsync({ name: newName.trim() })
      setNewName('')
      setCreating(false)
      navigate(`/courses/${res.id}`)
    } catch (err) {
      setCreateError(err instanceof Error ? err.message : 'Kunde inte skapa kurs')
    }
  }

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">Studier <span className="sep">/</span> Översikt</div>
          <h1 className="page-head__title">Mina kurser</h1>
          {courses && (
            <div className="page-head__sub">
              {courses.length} {courses.length === 1 ? 'aktiv kurs' : 'aktiva kurser'}
            </div>
          )}
        </div>
        <div className="page-head__actions">
          <button className="btn btn--primary" onClick={() => setCreating(c => !c)}>
            <Icon name="plus" size={14} /> Ny kurs
          </button>
        </div>
      </header>

      {/* Inline create form */}
      {creating && (
        <form onSubmit={handleCreate} className="create-row">
          <input
            autoFocus
            className="text-input"
            value={newName}
            onChange={e => setNewName(e.target.value)}
            placeholder="Kursnamn, t.ex. ASP.NET Core Web API..."
            style={{ maxWidth: 420 }}
          />
          <button
            type="submit"
            className="btn btn--primary"
            disabled={createCourse.isPending || !newName.trim()}
          >
            {createCourse.isPending ? 'Skapar...' : 'Skapa'}
          </button>
          <button
            type="button"
            className="btn btn--ghost"
            onClick={() => { setCreating(false); setNewName(''); setCreateError(null) }}
          >
            Avbryt
          </button>
          {createError && <p className="error-msg" role="alert">{createError}</p>}
        </form>
      )}

      {/* Stats strip */}
      {!isLoading && !error && (
        <section className="stats-strip" aria-label="Statistik">
          <div className="stat">
            <div className="stat__label">Aktiva kurser</div>
            <div className="stat__value">{courses?.length ?? 0}</div>
          </div>
          <div className="stat">
            <div className="stat__label">Frågor i banken</div>
            <div className="stat__value">{totalQuestions}</div>
          </div>
          <div className="stat">
            <div className="stat__label">Snittbehärskning</div>
            <div className="stat__value">{avgMastery}<span className="pc">%</span></div>
          </div>
          <div className="stat">
            <div className="stat__label">Redo för tentan</div>
            <div className="stat__value">
              <span className="accent">{readyCount}</span>
              {' '}<span style={{ color: 'var(--ink-4)', fontSize: 18 }}>/ {courses?.length ?? 0}</span>
            </div>
          </div>
        </section>
      )}

      {isLoading ? (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          {[1, 2, 3].map(i => <div key={i} className="loading-line" style={{ height: 80, borderRadius: 10 }} />)}
        </div>
      ) : error ? (
        <div className="state-card" role="alert">
          <div className="state-card__title">Kunde inte ladda kurser</div>
          <div className="state-card__body">Kontrollera att backend kör och ladda om sidan.</div>
        </div>
      ) : !courses?.length ? (
        <div className="state-card">
          <div className="state-card__title">Inga kurser ännu</div>
          <div className="state-card__body">Klicka på "Ny kurs" ovan för att komma igång.</div>
        </div>
      ) : (
        <>
          <div className="subhead">
            <div className="subhead__title">Aktiva kurser</div>
            <div className="subhead__meta">Sorterat efter mastery</div>
          </div>
          <div className="courses-grid">
            {[...courses]
              .sort((a, b) => b.masteryPercentage - a.masteryPercentage)
              .map(course => {
                const mastery = Math.round(course.masteryPercentage)
                const ready = course.masteryPercentage >= 85
                return (
                  <Link
                    key={course.id}
                    to={`/courses/${course.id}`}
                    className="course-card"
                  >
                    <div>
                      <div className="course-card__title">{course.name}</div>
                      <div className="course-card__sub">
                        {course.questionCount} {course.questionCount === 1 ? 'fråga' : 'frågor'}
                      </div>
                    </div>
                    <div className="course-card__progress">
                      <div className="progress-row">
                        <span>Behärskning</span>
                        <span className="pct">{mastery}%</span>
                      </div>
                      <div className={'progress-bar' + (mastery < 50 ? ' muted' : '')}>
                        <div
                          className="progress-bar__fill"
                          style={{ transform: `scaleX(${course.masteryPercentage / 100})` }}
                        />
                      </div>
                    </div>
                    <div className="course-card__meta">
                      {ready
                        ? <span className="badge">Redo för tentan</span>
                        : <span style={{ fontSize: 12, color: 'var(--ink-4)' }}>Pågående</span>
                      }
                    </div>
                    <div className="course-card__chev">
                      <Icon name="chevron-right" size={18} />
                    </div>
                  </Link>
                )
              })}
          </div>
        </>
      )}
    </div>
  )
}
