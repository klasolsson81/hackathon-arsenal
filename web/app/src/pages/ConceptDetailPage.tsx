import { useState } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import { useCourse, useCourseConcepts, useConceptDetail, useStartExercise, useStartAttempt } from '@/hooks/useCourses'
import { Icon } from '@/components/Icon'

const STATUS_LABEL: Record<string, string> = {
  strong: 'Bra koll', ok: 'Träna mer', weak: 'Träna mer', untested: 'Inte testad',
}
const STATUS_COLOR: Record<string, string> = {
  strong: 'var(--green)', ok: 'var(--amber)', weak: 'var(--amber)', untested: 'var(--ink-4)',
}

function relativeTime(iso: string): string {
  const diff = Date.now() - new Date(iso).getTime()
  const days = Math.floor(diff / 86400000)
  if (days === 0) return 'idag'
  if (days === 1) return 'igår'
  if (days < 7) return `${days} dagar sedan`
  return new Date(iso).toLocaleDateString('sv-SE', { day: 'numeric', month: 'short' })
}

function MaterialTypeIcon({ type }: { type: string }) {
  const name = type === 'PDF' ? 'pdf' : type === 'YouTube' ? 'play' : 'text'
  return <Icon name={name} size={15} />
}

export default function ConceptDetailPage() {
  const { courseId, conceptId } = useParams<{ courseId: string; conceptId: string }>()
  const navigate = useNavigate()
  const { data: course } = useCourse(courseId!)
  const { data: concepts } = useCourseConcepts(courseId!)
  const { data: detail, isLoading: detailLoading } = useConceptDetail(courseId!, conceptId!)
  const startExercise = useStartExercise(courseId!)
  const startAttempt = useStartAttempt(courseId!)
  const [practicing, setPracticing] = useState(false)
  const [exerciseStatus, setExerciseStatus] = useState<string | null>(null)

  // Instant cached data from concepts list (populated when user came from dashboard/areas)
  const cached = concepts?.find(c => c.id === conceptId)
  const name = cached?.name ?? detail?.name ?? ''
  const status = cached?.status ?? detail?.mastery.status ?? 'untested'
  const questionCount = cached?.questionCount ?? detail?.mastery.questionCount ?? 0
  const totalAnswers = cached?.totalAnswers ?? detail?.mastery.totalAnswers ?? 0
  const masteryPercent = cached?.masteryPercent ?? detail?.mastery.masteryPercent ?? 0
  const correctAnswers = cached?.correctAnswers ?? detail?.mastery.correctAnswers ?? 0
  const hasHeader = !!name

  async function handlePractice() {
    setPracticing(true)
    setExerciseStatus(`Skapar frågor om ${name}...`)
    try {
      await startExercise.mutateAsync(conceptId!)
      setExerciseStatus('Startar...')
      const attempt = await startAttempt.mutateAsync()
      navigate(`/attempts/${attempt.id}`)
    } catch {
      setPracticing(false)
      setExerciseStatus(null)
    }
  }

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">
            <Link to="/" style={{ color: 'var(--ink-2)' }}>Mina kurser</Link>
            <span className="sep">/</span>
            <Link to={`/courses/${courseId}`} style={{ color: 'var(--ink-2)' }}>{course?.name}</Link>
            <span className="sep">/</span>
            <Link to={`/courses/${courseId}/areas`} style={{ color: 'var(--ink-2)' }}>Områden</Link>
            <span className="sep">/</span>
            {hasHeader
              ? name
              : <span className="loading-line" style={{ display: 'inline-block', width: 100, height: 13, verticalAlign: 'middle' }} />}
          </div>
          {hasHeader ? (
            <h1 className="page-head__title serif">{name}</h1>
          ) : (
            <div className="loading-line" style={{ width: 300, height: 42, marginTop: 8, borderRadius: 6 }} />
          )}
          <div className="page-head__sub" style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
            {hasHeader ? (
              <>
                <span style={{ color: STATUS_COLOR[status], fontWeight: 600, fontSize: 13 }}>
                  {STATUS_LABEL[status]}
                </span>
                <span style={{ color: 'var(--ink-5)' }}>·</span>
                <span>{questionCount} frågor · {totalAnswers} svar</span>
              </>
            ) : (
              <div className="loading-line" style={{ width: 160, height: 13 }} />
            )}
          </div>
        </div>
      </header>

      {/* 1. Nyckelpunkter ÖVERST — snabb översikt */}
      {detailLoading ? (
        <div className="concept-detail-card" style={{ marginTop: 0 }}>
          <div className="concept-detail-card__title">Viktigt att kunna</div>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
            {[92, 78, 85].map((w, i) => (
              <div key={i} className="loading-line" style={{ height: 18, width: `${w}%` }} />
            ))}
          </div>
        </div>
      ) : detail?.keyPoints && detail.keyPoints.length > 0 ? (
        <div className="concept-detail-card" style={{ marginTop: 0 }}>
          <div className="concept-detail-card__title">Viktigt att kunna</div>
          <ul className="concept-keypoints">
            {detail.keyPoints.map((kp, i) => (
              <li key={i} className="concept-keypoint">
                <span className="concept-keypoint__check">✓</span>
                <span>{kp}</span>
              </li>
            ))}
          </ul>
        </div>
      ) : null}

      {/* 2. AI-förklaring */}
      <div className="dash-overview" style={{ marginTop: 16, maxWidth: 720 }}>
        <div className="dash-overview__label">OM DETTA OMRÅDE</div>
        {detailLoading ? (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
            {[92, 86, 80, 70, 60].map((w, i) => (
              <div key={i} className="loading-line" style={{ height: 16, width: `${w}%` }} />
            ))}
          </div>
        ) : detail?.explanation ? (
          <div className="concept-explanation">
            {detail.explanation.split(/\n\n+/).map((para, i) => (
              <p key={i} className="concept-explanation__para">{para.trim()}</p>
            ))}
          </div>
        ) : (
          <p className="dash-overview__body" style={{ marginBottom: 0, color: 'var(--ink-3)', fontStyle: 'italic' }}>
            AI-förklaringen kunde inte genereras just nu. Du kan ändå öva på området nedan.
          </p>
        )}
      </div>

      {/* 3. Din behärskning */}
      <div className="concept-detail-card" style={{ marginTop: 16 }}>
        <div className="concept-detail-card__title">Din behärskning</div>
        {totalAnswers === 0 ? (
          <p style={{ fontSize: 14, color: 'var(--ink-3)', margin: 0, fontStyle: 'italic' }}>
            Inte testad ännu. Öva för att se hur väl du kan området.
          </p>
        ) : (
          <>
            <div className="card__value-row" style={{ marginBottom: 16 }}>
              <div className="card__value">
                {Math.round(masteryPercent)}<span className="pc">%</span>
              </div>
              <div className="card__threshold">Tröskel 85%</div>
            </div>
            <div className="mastery-bar" style={{ marginBottom: 10 }}>
              <div className="mastery-bar__fill" style={{ width: masteryPercent + '%' }} />
              <div className="mastery-bar__threshold" style={{ left: '85%' }} />
            </div>
            <div style={{ fontSize: 13, color: 'var(--ink-3)' }}>
              {correctAnswers} rätt av {totalAnswers} svar
            </div>
          </>
        )}
      </div>

      {/* 4. Material */}
      <div className="concept-detail-card" style={{ marginTop: 16 }}>
        <div className="concept-detail-card__title">Material som täcker detta område</div>
        {detailLoading ? (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
            {[1, 2].map(i => <div key={i} className="loading-line" style={{ height: 46, borderRadius: 6 }} />)}
          </div>
        ) : !detail || detail.materials.length === 0 ? (
          <p style={{ fontSize: 13, color: 'var(--ink-4)', margin: 0, fontStyle: 'italic' }}>
            Inga material kopplade ännu — frågor genereras direkt från AI.
          </p>
        ) : (
          <ul className="materials-list">
            {detail.materials.map(m => (
              <li key={m.id} className="material-row">
                <span className="material-row__icon"><MaterialTypeIcon type={m.materialType} /></span>
                <span className="material-row__name">{m.fileName}</span>
                <span className="material-row__meta">
                  <span>{m.materialType}</span>
                  <span className="material-row__dot">·</span>
                  <span>{relativeTime(m.createdAt)}</span>
                </span>
              </li>
            ))}
          </ul>
        )}
      </div>

      {/* 5. CTA */}
      <div className="concept-cta" style={{ marginTop: 24 }}>
        <div style={{ flex: 1, minWidth: 0 }}>
          <div className="concept-cta__title">Öva på detta område</div>
          {practicing ? (
            <div className="concept-cta__steps">
              <div className={'concept-cta__step' + (exerciseStatus?.startsWith('Skapar') ? ' concept-cta__step--active' : ' concept-cta__step--done')}>
                {exerciseStatus?.startsWith('Skapar')
                  ? <span className="spinner" style={{ width: 13, height: 13 }} />
                  : <span className="concept-cta__tick">✓</span>}
                Skapar frågor om {name}...
              </div>
              {exerciseStatus === 'Startar...' && (
                <div className="concept-cta__step concept-cta__step--active">
                  <span className="spinner" style={{ width: 13, height: 13 }} />
                  Startar övning...
                </div>
              )}
            </div>
          ) : (
            <div className="concept-cta__desc">Vi skapar 3–5 riktade frågor om bara detta område</div>
          )}
        </div>
        <button
          className="btn btn--lg concept-cta__btn"
          onClick={handlePractice}
          disabled={practicing}
        >
          {practicing ? (
            <>
              <span className="spinner" />
              {exerciseStatus?.startsWith('Skapar') ? 'Skapar...' : 'Startar...'}
            </>
          ) : (
            'Starta övning'
          )}
        </button>
      </div>
    </div>
  )
}
