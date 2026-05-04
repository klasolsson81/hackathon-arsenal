import { useParams, useNavigate, Link } from 'react-router-dom'
import { useCourse, useCourseConcepts } from '@/hooks/useCourses'
import { Icon } from '@/components/Icon'
import type { ConceptMasteryDto } from '@/types/api'

const STATUS_ORDER: Record<string, number> = { weak: 0, ok: 1, strong: 2, untested: 3 }
const STATUS_LABEL: Record<string, string> = {
  strong: 'Bra koll', ok: 'Träna mer', weak: 'Träna mer', untested: 'Inte testad',
}
const STATUS_COLOR: Record<string, string> = {
  strong: 'var(--green)', ok: 'var(--amber)', weak: 'var(--amber)', untested: 'var(--ink-4)',
}

function AreaRow({ concept, courseId }: {
  concept: ConceptMasteryDto
  courseId: string
}) {
  const navigate = useNavigate()
  return (
    <button
      className="area-row"
      onClick={() => navigate(`/courses/${courseId}/areas/${concept.id}`)}
    >
      <div className="area-row__main">
        <div className="area-row__name">{concept.name}</div>
        <div className="area-row__pip" style={{ color: STATUS_COLOR[concept.status] }}>
          {concept.status === 'strong' && <Icon name="check" size={11} />}
          {' '}{STATUS_LABEL[concept.status]}
        </div>
      </div>
      <div className="area-row__bar-wrap">
        {concept.totalAnswers > 0 ? (
          <>
            <div className="area-row__bar">
              <div className="area-row__bar-fill" style={{
                width: concept.masteryPercent + '%',
                background: STATUS_COLOR[concept.status],
              }} />
            </div>
            <span className="area-row__pct">{Math.round(concept.masteryPercent)}%</span>
          </>
        ) : (
          <span className="area-row__no-data">Inga svar än</span>
        )}
      </div>
      <div className="area-row__meta">{concept.questionCount} frågor</div>
      <Icon name="chevron-right" size={14} />
    </button>
  )
}

export default function AreasPage() {
  const { courseId } = useParams<{ courseId: string }>()
  const { data: course } = useCourse(courseId!)
  const { data: concepts, isLoading } = useCourseConcepts(courseId!)

  const sorted = concepts
    ? [...concepts].sort((a, b) => (STATUS_ORDER[a.status] ?? 9) - (STATUS_ORDER[b.status] ?? 9))
    : []

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">
            <Link to="/" style={{ color: 'var(--ink-2)' }}>Mina kurser</Link>
            <span className="sep">/</span>
            <Link to={`/courses/${courseId}`} style={{ color: 'var(--ink-2)' }}>{course?.name}</Link>
            <span className="sep">/</span>
            Områden
          </div>
          <h1 className="page-head__title">Områden</h1>
          <div className="page-head__sub">Välj ett område för att läsa mer och öva.</div>
        </div>
      </header>

      {isLoading && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 8, marginTop: 24 }}>
          {[1, 2, 3, 4].map(i => <div key={i} className="loading-line" style={{ height: 64, borderRadius: 8 }} />)}
        </div>
      )}

      {!isLoading && sorted.length === 0 && (
        <div className="state-card" style={{ marginTop: 40 }}>
          <div className="state-card__title">Inga områden än</div>
          <div className="state-card__body">Generera ett quiz från ditt material för att skapa områden.</div>
          <Link to={`/courses/${courseId}/quiz`} style={{ display: 'inline-block', marginTop: 20, color: 'var(--oxblood)', fontSize: 14, fontWeight: 600 }}>
            Gå till quiz →
          </Link>
        </div>
      )}

      {!isLoading && sorted.length > 0 && (
        <div className="areas-list">
          {sorted.map(c => (
            <AreaRow
              key={c.id}
              concept={c}
              courseId={courseId!}
            />
          ))}
        </div>
      )}
    </div>
  )
}
