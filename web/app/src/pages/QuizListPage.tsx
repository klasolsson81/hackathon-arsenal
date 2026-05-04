import { useState } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import { useCourse, useMaterials, useGenerateQuiz, useStartAttempt } from '@/hooks/useCourses'
import { ApiError } from '@/lib/api'
import { Icon } from '@/components/Icon'

type QuizPhase = 'idle' | 'generating' | 'starting'

const ERROR_MESSAGES: Record<string, string> = {
  AI_ERROR:    'AI-genereringen misslyckades. Försök igen.',
  NOT_FOUND:   'Kursen hittades inte.',
  NO_MATERIAL: 'Inget material att generera quiz från. Lägg till material först.',
  NO_QUIZ:     'Inget quiz finns. Generera ett quiz från ditt material.',
}

export default function QuizListPage() {
  const { courseId } = useParams<{ courseId: string }>()
  const navigate = useNavigate()
  const { data: course, isLoading } = useCourse(courseId!)
  const { data: materials } = useMaterials(courseId!)
  const generateQuiz = useGenerateQuiz(courseId!)
  const startAttempt = useStartAttempt(courseId!)

  const [quizPhase, setQuizPhase] = useState<QuizPhase>('idle')
  const [quizError, setQuizError] = useState<string | null>(null)

  function resolveError(err: unknown): string {
    if (err instanceof ApiError) return ERROR_MESSAGES[err.code] ?? err.message
    return err instanceof Error ? err.message : 'Något gick fel'
  }

  async function handleGenerateQuiz() {
    setQuizError(null)
    setQuizPhase('generating')
    try {
      await generateQuiz.mutateAsync()
      setQuizPhase('starting')
      const attempt = await startAttempt.mutateAsync()
      navigate(`/attempts/${attempt.id}`)
    } catch (err) {
      setQuizError(resolveError(err))
      setQuizPhase('idle')
    }
  }

  async function handleStart() {
    setQuizError(null)
    setQuizPhase('starting')
    try {
      const attempt = await startAttempt.mutateAsync()
      navigate(`/attempts/${attempt.id}`)
    } catch (err) {
      setQuizError(resolveError(err))
      setQuizPhase('idle')
    }
  }

  if (isLoading) return (
    <div className="page">
      <div style={{ display: 'flex', flexDirection: 'column', gap: 16, paddingTop: 40 }}>
        <div className="loading-line" style={{ width: 160, height: 20 }} />
        <div className="loading-line" style={{ height: 80, borderRadius: 10, marginTop: 16 }} />
      </div>
    </div>
  )

  const quizzes = course?.quizzes ?? []
  const materialCount = materials?.length ?? 0

  function formatDate(iso: string) {
    return new Date(iso).toLocaleDateString('sv-SE', { day: 'numeric', month: 'long', year: 'numeric' })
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
            Quiz
          </div>
          <h1 className="page-head__title">Quiz</h1>
        </div>
        <div className="page-head__actions">
          <button
            className="btn btn--primary"
            onClick={handleGenerateQuiz}
            disabled={quizPhase !== 'idle'}
          >
            <Icon name="sparkle" size={14} /> Skapa nytt quiz
          </button>
        </div>
      </header>

      {/* Generation overlay */}
      {quizPhase !== 'idle' && (
        <div className="quiz-gen-status" role="status" aria-live="polite">
          <div className="quiz-gen-status__step quiz-gen-status__step--done">
            <Icon name="check" size={14} /> Material samlade
          </div>
          <div className={
            'quiz-gen-status__step' +
            (quizPhase === 'generating' ? ' quiz-gen-status__step--active' : ' quiz-gen-status__step--done')
          }>
            {quizPhase === 'generating'
              ? <><span className="spinner spinner--dark" /> AI genererar frågor <span className="quiz-gen-status__hint">(15–20 sek)</span></>
              : <><Icon name="check" size={14} /> AI klar</>}
          </div>
          {quizPhase === 'starting' && (
            <div className="quiz-gen-status__step quiz-gen-status__step--active">
              <span className="spinner spinner--dark" /> Startar quiz...
            </div>
          )}
        </div>
      )}

      {quizError && <p className="error-msg" role="alert" style={{ marginTop: 16 }}>{quizError}</p>}

      {/* Content */}
      {quizzes.length === 0 ? (
        <div className="state-card" style={{ marginTop: 40 }}>
          <div className="state-card__title">Inga quiz än</div>
          <div className="state-card__body">
            {materialCount > 0
              ? `Generera ditt första quiz från ${materialCount} ${materialCount === 1 ? 'källa' : 'källor'}.`
              : 'Lägg till material för att kunna generera quiz.'}
          </div>
          {materialCount === 0 && (
            <Link to={`/courses/${courseId}/material`} style={{ display: 'inline-block', marginTop: 20, color: 'var(--oxblood)', fontSize: 14, fontWeight: 600 }}>
              Lägg till material →
            </Link>
          )}
        </div>
      ) : (
        <div className="quiz-list">
          {quizzes.map((q, i) => (
            <div key={q.id} className="quiz-list-card">
              <div className="quiz-list-card__body">
                <div className="quiz-list-card__title">Quiz {quizzes.length - i}</div>
                <div className="quiz-list-card__meta">
                  {formatDate(q.generatedAt)} · {q.questionCount} frågor
                </div>
              </div>
              <button
                className="btn btn--primary btn--sm"
                onClick={handleStart}
                disabled={quizPhase !== 'idle'}
              >
                {quizPhase === 'starting' ? <><span className="spinner" style={{ width: 13, height: 13 }} /> Startar...</> : <><Icon name="play" size={12} /> Starta</>}
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
