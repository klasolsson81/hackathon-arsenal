import { useQueries } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { useCourses } from '@/hooks/useCourses'
import { api } from '@/lib/api'
import type { CourseProgressDto } from '@/types/api'
import { Icon } from '@/components/Icon'

export default function ResultsPage() {
  const { data: courses, isLoading, error } = useCourses()

  const progressQueries = useQueries({
    queries: (courses ?? []).map(course => ({
      queryKey: ['courses', course.id, 'progress'],
      queryFn: () => api<CourseProgressDto>(`/courses/${course.id}/progress`),
    })),
  })

  const isProgressLoading = progressQueries.some(q => q.isLoading)

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">Studier <span className="sep">/</span> Resultat</div>
          <h1 className="page-head__title">Resultat</h1>
          {courses && (
            <div className="page-head__sub">
              {courses.length} {courses.length === 1 ? 'kurs' : 'kurser'}
            </div>
          )}
        </div>
      </header>

      {isLoading || isProgressLoading ? (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          {[1, 2, 3].map(i => (
            <div key={i} className="loading-line" style={{ height: 110, borderRadius: 10 }} />
          ))}
        </div>
      ) : error ? (
        <div className="state-card" role="alert">
          <div className="state-card__title">Kunde inte ladda resultat</div>
          <div className="state-card__body">Kontrollera att backend kör och ladda om sidan.</div>
        </div>
      ) : !courses?.length ? (
        <div className="state-card">
          <div className="state-card__title">Inga kurser ännu</div>
          <div className="state-card__body">Skapa en kurs och kör ett quiz för att se ditt resultat.</div>
        </div>
      ) : (
        <div className="results-list">
          {courses.map((course, i) => {
            const progress = progressQueries[i]?.data
            const ready = progress?.readiness === 'redo'
            const mastery = progress
              ? Math.round(progress.masteryPercent)
              : Math.round(course.masteryPercentage)

            return (
              <div key={course.id} className="result-card">
                <div className="result-card__main">
                  <div className="result-card__title">{course.name}</div>
                  <div className="result-card__meta">
                    {progress ? (
                      <>
                        <span>{progress.correct} av {progress.attempted} rätt</span>
                        <span className="sep">·</span>
                        <span>Streak: {progress.streak}</span>
                        <span className="sep">·</span>
                        <span>{course.questionCount} frågor</span>
                      </>
                    ) : (
                      <span>{course.questionCount} frågor i banken</span>
                    )}
                  </div>
                  <div className="result-card__bar-row">
                    <span className="result-card__bar-label">Behärskning {mastery}%</span>
                  </div>
                  <div className="mastery-bar" style={{ marginTop: 8 }}>
                    <div className="mastery-bar__fill" style={{ width: mastery + '%' }} />
                    <div className="mastery-bar__threshold" style={{ left: '85%' }} />
                  </div>
                </div>
                <div className="result-card__side">
                  {ready
                    ? <span className="badge">Redo för tentan</span>
                    : <span className="badge badge--muted">Pågående</span>
                  }
                  <Link
                    to={`/courses/${course.id}`}
                    className="btn btn--ghost btn--sm"
                    style={{ marginTop: 10, display: 'inline-flex', alignItems: 'center', gap: 6 }}
                  >
                    <Icon name="plus" size={13} /> Träna mer
                  </Link>
                </div>
              </div>
            )
          })}
        </div>
      )}
    </div>
  )
}
