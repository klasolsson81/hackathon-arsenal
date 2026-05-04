import { useParams, useNavigate, Link } from 'react-router-dom'
import { useCourse, useCourseOverview, useCourseProgress, useMaterials, useCourseConcepts } from '@/hooks/useCourses'
import { ApiError } from '@/lib/api'
import { Icon } from '@/components/Icon'
import type { ConceptMasteryDto } from '@/types/api'

const STATUS_LABEL: Record<string, string> = {
  strong: 'Bra koll', ok: 'Träna mer', weak: 'Träna mer', untested: 'Inte testad',
}
const STATUS_COLOR: Record<string, string> = {
  strong: 'var(--green)', ok: 'var(--amber)', weak: 'var(--amber)', untested: 'var(--ink-4)',
}

function ConceptCard({ concept, courseId }: {
  concept: ConceptMasteryDto
  courseId: string
}) {
  const navigate = useNavigate()
  return (
    <button
      className="concept-card"
      onClick={() => navigate(`/courses/${courseId}/areas/${concept.id}`)}
      title={`Läs om ${concept.name}`}
    >
      <div className="concept-card__name">{concept.name}</div>
      <div className="concept-card__pip" style={{ color: STATUS_COLOR[concept.status] }}>
        {concept.status === 'strong' ? <><Icon name="check" size={11} /> </> : null}
        {STATUS_LABEL[concept.status]}
      </div>
      {concept.totalAnswers > 0 ? (
        <div className="concept-card__mastery">
          <div className="concept-card__bar">
            <div className="concept-card__bar-fill" style={{
              width: concept.masteryPercent + '%',
              background: STATUS_COLOR[concept.status],
            }} />
          </div>
          <span className="concept-card__pct">{Math.round(concept.masteryPercent)}%</span>
        </div>
      ) : (
        <div className="concept-card__no-data">Inga svar än</div>
      )}
      <div className="concept-card__meta">{concept.questionCount} frågor · {concept.totalAnswers} svar</div>
    </button>
  )
}

export default function CourseDashboardPage() {
  const { courseId } = useParams<{ courseId: string }>()
  const { data: course, isLoading, error } = useCourse(courseId!)
  const { data: overview, isLoading: overviewLoading } = useCourseOverview(courseId!)
  const { data: progress } = useCourseProgress(courseId!)
  const { data: materials } = useMaterials(courseId!)
  const { data: concepts, isLoading: conceptsLoading } = useCourseConcepts(courseId!)

  if (isLoading) return (
    <div className="page">
      <div style={{ display: 'flex', flexDirection: 'column', gap: 16, paddingTop: 40 }}>
        <div className="loading-line" style={{ width: 280, height: 36 }} />
        <div className="loading-line" style={{ width: 220, height: 18 }} />
        <div className="loading-line" style={{ height: 120, borderRadius: 10, marginTop: 16 }} />
      </div>
    </div>
  )

  if (error) {
    const is404 = error instanceof ApiError && error.status === 404
    return (
      <div className="page">
        <div className="state-card" role="alert" style={{ marginTop: 60 }}>
          <div className="state-card__title">{is404 ? 'Kursen hittades inte' : 'Kunde inte ladda kursen'}</div>
          <div className="state-card__body">{is404 ? 'URL:en stämmer inte.' : 'Kontrollera att backend kör.'}</div>
          <Link to="/" style={{ display: 'inline-block', marginTop: 20, color: 'var(--oxblood)', fontSize: 14, fontWeight: 600 }}>← Tillbaka till kurser</Link>
        </div>
      </div>
    )
  }

  const materialCount = materials?.length ?? 0
  const quizCount = course?.quizzes?.length ?? 0
  const latestQuiz = course?.quizzes?.[course.quizzes.length - 1]

  function formatDate(iso: string) {
    return new Date(iso).toLocaleDateString('sv-SE', { day: 'numeric', month: 'short' })
  }

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">
            <Link to="/" style={{ color: 'var(--ink-2)' }}>Mina kurser</Link>
            <span className="sep">/</span>
            {course?.name}
          </div>
          <h1 className="page-head__title serif">{course?.name}</h1>
          <div className="page-head__sub">
            {materialCount} {materialCount === 1 ? 'källa' : 'källor'}
            {' · '}
            {course?.questionCount ?? 0} frågor
            {' · '}
            Behärskning {Math.round(course?.masteryPercentage ?? 0)}%
          </div>
        </div>
      </header>

      {/* AI-överblick */}
      {(overviewLoading || overview?.summary) && (
        <div className="dash-overview">
          <div className="dash-overview__label">AI-ÖVERBLICK</div>
          {overviewLoading ? (
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
              <div className="loading-line" style={{ height: 16, width: '90%' }} />
              <div className="loading-line" style={{ height: 16, width: '75%' }} />
              <div className="loading-line" style={{ height: 16, width: '60%' }} />
            </div>
          ) : (
            <>
              <p className="dash-overview__body">{overview!.summary}</p>
              {overview!.recommendation && (
                <div className="dash-overview__tip">
                  <strong>Tips:</strong> {overview!.recommendation}
                </div>
              )}
            </>
          )}
        </div>
      )}

      {/* Stats strip */}
      <div className="dash-stats" aria-label="Statistik">
        <div className="dash-stat">
          <div className="dash-stat__value">{materialCount}</div>
          <div className="dash-stat__label">Material</div>
        </div>
        <div className="dash-stat">
          <div className="dash-stat__value">{course?.questionCount ?? 0}</div>
          <div className="dash-stat__label">Frågor</div>
        </div>
        <div className="dash-stat">
          <div className="dash-stat__value">{Math.round(course?.masteryPercentage ?? 0)}<span className="dash-stat__unit">%</span></div>
          <div className="dash-stat__label">Behärskning</div>
        </div>
        <div className="dash-stat">
          <div className="dash-stat__value">{progress?.streak ?? 0}</div>
          <div className="dash-stat__label">Streak</div>
        </div>
      </div>

      {/* Concepts grid */}
      <section className="dash-section">
        <div className="dash-section__head">
          <div className="dash-section__title">Områden i kursen</div>
          <div className="dash-section__sub">Klicka för att läsa om området</div>
        </div>

        {conceptsLoading && (
          <div className="concepts-grid">
            {[1, 2, 3].map(i => (
              <div key={i} className="loading-line" style={{ height: 110, borderRadius: 10 }} />
            ))}
          </div>
        )}

        {!conceptsLoading && (!concepts || concepts.length === 0) && (
          <div className="dash-empty">
            Inga områden ännu — generera ett quiz från ditt material för att skapa områden.
          </div>
        )}

        {!conceptsLoading && concepts && concepts.length > 0 && (
          <div className="concepts-grid">
            {concepts.map(c => (
              <ConceptCard
                key={c.id}
                concept={c}
                courseId={courseId!}
              />
            ))}
          </div>
        )}
      </section>

      {/* Action grid */}
      <section className="dash-section">
        <div className="dash-section__head">
          <div className="dash-section__title">Mer att göra</div>
        </div>
        <div className="action-grid">
          <Link to={`/courses/${courseId}/material`} className="action-card">
            <div className="action-card__icon"><Icon name="pdf" size={18} /></div>
            <div className="action-card__title">Material</div>
            <div className="action-card__sub">Ladda upp PDF, YouTube, GitHub eller text</div>
            <div className="action-card__footer">{materialCount} {materialCount === 1 ? 'källa' : 'källor'} tillagda</div>
          </Link>

          <Link to={`/courses/${courseId}/quiz`} className="action-card">
            <div className="action-card__icon"><Icon name="play" size={18} /></div>
            <div className="action-card__title">Quiz</div>
            <div className="action-card__sub">Pluggquiz baserat på materialet</div>
            <div className="action-card__footer">
              {quizCount} quiz{latestQuiz ? ` · senaste: ${formatDate(latestQuiz.generatedAt)}` : ''}
            </div>
          </Link>

          <div className="action-card action-card--disabled">
            <div className="action-card__badge">Kommer snart</div>
            <div className="action-card__icon"><Icon name="sparkle" size={18} /></div>
            <div className="action-card__title">Övningar</div>
            <div className="action-card__sub">Övning på flera områden samtidigt</div>
          </div>

          <div className="action-card action-card--disabled">
            <div className="action-card__badge">Kommer snart</div>
            <div className="action-card__icon"><Icon name="text" size={18} /></div>
            <div className="action-card__title">Fråga AI</div>
            <div className="action-card__sub">Chatta med AI som expert på kursen</div>
          </div>
        </div>
      </section>
    </div>
  )
}
