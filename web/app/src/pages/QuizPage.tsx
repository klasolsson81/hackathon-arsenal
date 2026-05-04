import { useEffect, useRef, useState } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import { useAttempt, useSubmitAnswer, useExplainSimple } from '@/hooks/useAttempt'
import { ApiError } from '@/lib/api'
import { Icon } from '@/components/Icon'
import type { QuestionDto } from '@/types/api'

type AnswerRecord = {
  question: QuestionDto
  selectedIndex: number
  isCorrect: boolean
  explanation: string
  masteryPct: number
}

export default function QuizPage() {
  const { attemptId } = useParams<{ attemptId: string }>()
  const navigate = useNavigate()
  const { data: attempt, isLoading, error } = useAttempt(attemptId!)
  const submitAnswer = useSubmitAnswer(attemptId!)

  const storageKey = `quiz-progress-${attemptId}`

  const [currentIndex, setCurrentIndex] = useState<number>(() => {
    try {
      const s = sessionStorage.getItem(storageKey)
      const p = s ? JSON.parse(s) : null
      return (p?.index ?? 0) > 0 ? (p.index as number) : 0
    } catch { return 0 }
  })
  const [picked, setPicked] = useState<number | null>(null)
  const [submitted, setSubmitted] = useState(false)
  const [submitError, setSubmitError] = useState<string | null>(null)
  const [answers, setAnswers] = useState<AnswerRecord[]>(() => {
    try {
      const s = sessionStorage.getItem(storageKey)
      const p = s ? JSON.parse(s) : null
      return Array.isArray(p?.savedAnswers) && p.savedAnswers.length > 0 ? (p.savedAnswers as AnswerRecord[]) : []
    } catch { return [] }
  })
  const [simpleExplanation, setSimpleExplanation] = useState<string | null>(null)
  const [loadingExplain, setLoadingExplain] = useState(false)
  const [done, setDone] = useState<boolean>(() => {
    try {
      const s = sessionStorage.getItem(storageKey)
      const p = s ? JSON.parse(s) : null
      return (p?.done as boolean) ?? false
    } catch { return false }
  })
  const [masteryBarWidth, setMasteryBarWidth] = useState(0)

  const nextBtnRef = useRef<HTMLButtonElement>(null)
  const currentQuestion = attempt?.questions[currentIndex]
  const explainMutation = useExplainSimple(currentQuestion?.id ?? '')

  // Persist progress
  useEffect(() => {
    if (currentIndex === 0 && answers.length === 0 && !done) return
    sessionStorage.setItem(storageKey, JSON.stringify({ index: currentIndex, savedAnswers: answers, done }))
  }, [currentIndex, answers, done, storageKey])

  // Auto-focus next button after submit
  useEffect(() => {
    if (submitted) nextBtnRef.current?.focus()
  }, [submitted])

  // Animate mastery bar on completion
  useEffect(() => {
    if (done && answers.length > 0) {
      const lastMastery = answers[answers.length - 1].masteryPct
      const t = setTimeout(() => setMasteryBarWidth(lastMastery), 220)
      return () => clearTimeout(t)
    }
  }, [done, answers])

  async function handleSubmit() {
    if (picked === null || submitted || !currentQuestion) return
    setSubmitError(null)
    try {
      const res = await submitAnswer.mutateAsync({
        questionId: currentQuestion.id,
        selectedOptionIndex: picked,
      })
      setSubmitted(true)
      setAnswers(prev => [...prev, {
        question: currentQuestion,
        selectedIndex: picked,
        isCorrect: res.isCorrect,
        explanation: res.explanation,
        masteryPct: res.newMasteryPercentage,
      }])
    } catch (err) {
      setSubmitError(err instanceof Error ? err.message : 'Kunde inte skicka svar')
    }
  }

  async function handleExplainSimple() {
    if (!currentQuestion || picked === null) return
    setLoadingExplain(true)
    try {
      const res = await explainMutation.mutateAsync(picked)
      setSimpleExplanation(res.explanation)
    } catch { /* non-critical */ } finally {
      setLoadingExplain(false)
    }
  }

  function handleNext() {
    if (!attempt) return
    if (currentIndex >= attempt.questions.length - 1) {
      sessionStorage.removeItem(storageKey)
      setDone(true)
      return
    }
    setCurrentIndex(i => i + 1)
    setPicked(null)
    setSubmitted(false)
    setSubmitError(null)
    setSimpleExplanation(null)
  }

  /* ── Loading ── */
  if (isLoading) return (
    <div className="page">
      <div style={{ display: 'flex', flexDirection: 'column', gap: 16, paddingTop: 40 }}>
        <div className="loading-line" style={{ width: 240, height: 20 }} />
        <div className="loading-line" style={{ width: '100%', height: 6, borderRadius: 99, marginTop: 8 }} />
        <div className="loading-line" style={{ width: '70%', height: 36, marginTop: 32 }} />
        {[1, 2, 3, 4].map(i => <div key={i} className="loading-line" style={{ height: 64, borderRadius: 10 }} />)}
      </div>
    </div>
  )

  /* ── Error ── */
  if (error || !attempt) {
    const is404 = error instanceof ApiError && error.status === 404
    return (
      <div className="page">
        <div className="state-card" role="alert" style={{ marginTop: 60 }}>
          <div className="state-card__title">
            {is404 ? 'Quizet hittades inte' : 'Kunde inte ladda quizet'}
          </div>
          <div className="state-card__body">
            {is404 ? 'Sessionen kan ha gått ut. Starta ett nytt quiz.' : 'Kontrollera att backend kör.'}
          </div>
          <Link to="/" style={{ display: 'inline-block', marginTop: 20, color: 'var(--oxblood)', fontSize: 14, fontWeight: 600 }}>
            ← Tillbaka till kurser
          </Link>
        </div>
      </div>
    )
  }

  /* ── Completion ── */
  if (done) {
    const correct = answers.filter(a => a.isCorrect).length
    const total = attempt.questions.length
    const pct = total > 0 ? Math.round((correct / total) * 100) : 0
    const lastMastery = answers[answers.length - 1]?.masteryPct ?? 0
    const ready = lastMastery >= 85

    return (
      <div className="page">
        <header className="page-head">
          <div>
            <div className="page-head__crumb">
              <Link to="/" style={{ color: 'var(--ink-2)' }}>Mina kurser</Link>
              <span className="sep">/</span> Resultat
            </div>
            <h1 className="page-head__title">Klar!</h1>
          </div>
          <div className="page-head__actions">
            <Link to="/" className="btn btn--ghost">
              <Icon name="arrow-left" size={14} /> Tillbaka
            </Link>
          </div>
        </header>

        <div className="complete-wrap">
          {/* Score hero */}
          <section className="complete-hero">
            <div className="complete-hero__score">
              <span>{correct}</span>
              <span className="slash">/</span>
              <span className="of">{total}</span>
            </div>
            <div className="complete-hero__right">
              <div className="complete-hero__eyebrow">Resultat</div>
              <div className="complete-hero__title">{correct} av {total} rätt</div>
              <div className="complete-hero__sub">
                {ready
                  ? 'Du ligger över tentans tröskel — bra jobbat.'
                  : 'Lite kvar till tentans tröskel.'}
              </div>
            </div>
          </section>

          {/* Mastery card */}
          <div className="card" style={{ marginTop: 24 }}>
            <div className="card__head">
              <span className="card__label">Behärskning</span>
              <span className="card__delta">{Math.round(lastMastery)}% totalt</span>
            </div>
            <div className="card__value-row">
              <div className="card__value">{pct}<span className="pc">%</span></div>
              <span className="card__threshold">
                Tröskel för tentan: <strong style={{ color: 'var(--ink-2)' }}>85%</strong>
              </span>
            </div>
            <div className="mastery-bar">
              <div className="mastery-bar__fill" style={{ width: masteryBarWidth + '%' }} />
              <div className="mastery-bar__threshold" style={{ left: '85%' }} />
            </div>
          </div>

          {/* Verdict */}
          <div className={'verdict' + (ready ? ' go' : '')}>
            <div className="verdict__icon">{ready ? '✓' : '·'}</div>
            <div>
              <div className="verdict__title">
                {ready ? 'Du är redo för tentan' : `Fortsätt plugga — du är ${pct}% där`}
              </div>
              <p className="verdict__body">
                {ready
                  ? 'Behärskning ligger över 85%. Bra jobbat — ta en paus och repetera lätt imorgon.'
                  : 'Kör om quizet för att förbättra resultatet och stärka behärskningen.'}
              </p>
            </div>
          </div>

          {/* Breakdown */}
          <section className="breakdown">
            <div className="subhead">
              <div className="subhead__title">Detaljerad genomgång</div>
              <div className="subhead__meta">{correct} rätt · {total - correct} fel</div>
            </div>
            <div className="breakdown__list">
              {answers.map((a, i) => (
                <div key={i} className="breakdown__row">
                  <div className="bd-num">{String(i + 1).padStart(2, '0')}</div>
                  <div className="bd-q">{a.question.text}</div>
                  <div className={'bd-result ' + (a.isCorrect ? 'right' : 'wrong')}>
                    {a.isCorrect
                      ? <><Icon name="check" size={12} /> Rätt</>
                      : <><Icon name="x" size={12} /> Fel</>}
                  </div>
                </div>
              ))}
            </div>
          </section>

          <div className="complete-foot">
            <button
              className="btn btn--secondary btn--lg"
              onClick={() => navigate(`/courses/${attempt.courseId}`)}
            >
              <Icon name="play" size={13} /> Ny omgång
            </button>
            <button className="btn btn--primary btn--lg" onClick={() => navigate('/')}>
              Tillbaka till kurser <Icon name="arrow-right" size={14} />
            </button>
          </div>
        </div>
      </div>
    )
  }

  /* ── No questions ── */
  if (!currentQuestion) return (
    <div className="page">
      <div className="state-card" style={{ marginTop: 60 }}>
        <div className="state-card__title">Inga frågor hittades</div>
        <div className="state-card__body">Lägg till material för att generera frågor.</div>
      </div>
    </div>
  )

  /* ── Active quiz ── */
  const total = attempt.questions.length
  const pct = Math.round((currentIndex / total) * 100)
  const pctAfter = Math.round(((currentIndex + 1) / total) * 100)
  const correct = answers.filter(a => a.isCorrect).length
  const lastAnswer = answers[answers.length - 1]

  return (
    <div className="page">
      <header className="page-head">
        <div>
          <div className="page-head__crumb">
            <Link to="/"
              onClick={e => {
                if (answers.length > 0 && !window.confirm('Vill du avsluta quizet? Dina svar är sparade.')) {
                  e.preventDefault()
                }
              }}
              style={{ color: 'var(--ink-2)' }}
            >
              Mina kurser
            </Link>
            <span className="sep">/</span> Quiz
          </div>
          <h1 className="page-head__title">{currentQuestion.text.length > 60 ? 'Quiz' : 'Quiz'}</h1>
        </div>
        <div className="page-head__actions">
          <Link
            to="/"
            className="btn btn--ghost"
            onClick={e => {
              if (answers.length > 0 && !window.confirm('Vill du avsluta quizet? Dina svar är sparade.')) {
                e.preventDefault()
              }
            }}
          >
            <Icon name="x" size={14} /> Avbryt
          </Link>
        </div>
      </header>

      <div className="quiz-wrap">
        {/* Progress */}
        <div className="quiz-top">
          <div className="quiz-top__row">
            <span className="quiz-top__label">Fråga {currentIndex + 1} av {total}</span>
            <span className="quiz-top__meta">
              {submitted ? pctAfter : pct}% klart
              {answers.length > 0 && ` · ${correct}/${answers.length} rätt`}
            </span>
          </div>
          <div className="quiz-progress">
            <div className="quiz-progress__fill" style={{ width: (submitted ? pctAfter : pct) + '%' }} />
          </div>
        </div>

        {/* Question */}
        <h2 className="quiz-question">{currentQuestion.text}</h2>

        {/* Options */}
        <div className="quiz-options" role="group" aria-label="Svarsalternativ">
          {currentQuestion.options.map((option, i) => {
            const isCorrect = i === currentQuestion.correctOptionIndex
            let cls = 'opt'
            if (submitted) {
              if (isCorrect) cls += ' correct'
              else if (i === picked) cls += ' incorrect'
              else cls += ' dim'
            } else if (picked === i) {
              cls += ' selected'
            }

            return (
              <button
                key={i}
                className={cls}
                disabled={submitted || submitAnswer.isPending}
                aria-pressed={picked === i}
                onClick={() => !submitted && setPicked(i)}
              >
                <div className="opt__letter">
                  {submitAnswer.isPending && picked === i ? '…' : String.fromCharCode(65 + i)}
                </div>
                <div className="opt__body">{option}</div>
                <div className="opt__tick">
                  {submitted && isCorrect && <Icon name="check" size={14} />}
                  {submitted && i === picked && !isCorrect && <Icon name="x" size={14} />}
                  {!submitted && picked === i && <Icon name="check" size={14} />}
                </div>
              </button>
            )
          })}
        </div>

        {submitError && <p className="error-msg" role="alert">{submitError}</p>}

        {/* Feedback */}
        {submitted && lastAnswer && (
          <div className={'feedback ' + (lastAnswer.isCorrect ? 'correct' : 'wrong')}>
            <div className="feedback__head">
              <span className={'feedback__verdict ' + (lastAnswer.isCorrect ? 'right' : 'miss')}>
                {lastAnswer.isCorrect
                  ? <><Icon name="check" size={14} /> Rätt svar</>
                  : <><Icon name="x" size={14} /> Inte riktigt — rätt svar är {String.fromCharCode(65 + currentQuestion.correctOptionIndex)}</>}
              </span>
              {!lastAnswer.isCorrect && (
                <button className="btn--link" onClick={handleExplainSimple} disabled={loadingExplain}>
                  {loadingExplain ? 'Förklarar...' : simpleExplanation ? 'Visa originalförklaringen' : 'Förklara enklare'}
                </button>
              )}
            </div>
            <p className="feedback__body">
              {simpleExplanation && !lastAnswer.isCorrect ? simpleExplanation : lastAnswer.explanation}
            </p>
          </div>
        )}

        {/* Quiz actions */}
        <div className="quiz-actions">
          <button className="btn btn--ghost" disabled>
            <Icon name="arrow-left" size={14} /> Föregående
          </button>
          {!submitted ? (
            <button
              className="btn btn--primary btn--lg"
              disabled={picked === null || submitAnswer.isPending}
              onClick={handleSubmit}
            >
              {submitAnswer.isPending ? 'Skickar...' : 'Svara'}
            </button>
          ) : (
            <button
              ref={nextBtnRef}
              className="btn btn--primary btn--lg"
              onClick={handleNext}
            >
              {currentIndex >= total - 1 ? 'Se resultat' : <>Nästa fråga <Icon name="arrow-right" size={14} /></>}
            </button>
          )}
        </div>
      </div>
    </div>
  )
}
