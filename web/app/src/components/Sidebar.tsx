import { useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { Icon } from './Icon'
import { useCourses, useCourse, useMaterials, useCourseConcepts } from '@/hooks/useCourses'
import { useAttempt } from '@/hooks/useAttempt'

export function Sidebar() {
  const location = useLocation()
  const navigate = useNavigate()
  const { data: courses } = useCourses()
  const [showPicker, setShowPicker] = useState(false)

  // Detect course context from pathname
  const courseIdFromRoute = location.pathname.match(/^\/courses\/([^/]+)/)?.[1] ?? null
  const attemptIdFromRoute = location.pathname.match(/^\/attempts\/([^/]+)/)?.[1] ?? ''

  // When on attempt route, fetch attempt to get courseId (deduped with QuizPage)
  const { data: attempt } = useAttempt(attemptIdFromRoute)
  const activeCourseId = courseIdFromRoute ?? attempt?.courseId ?? null

  // Fetch counts for contextual section (all deduped with page-level queries)
  const { data: contextCourse } = useCourse(activeCourseId ?? '')
  const { data: contextMaterials } = useMaterials(activeCourseId ?? '')
  const { data: contextConcepts } = useCourseConcepts(activeCourseId ?? '')

  const activePage =
    location.pathname === '/'         ? 'courses' :
    location.pathname === '/results'  ? 'results' :
    location.pathname === '/settings' ? 'settings' :
    null

  const activeSub = courseIdFromRoute
    ? (location.pathname.endsWith('/material') ? 'material' :
       location.pathname.endsWith('/quiz')     ? 'quiz' :
       /\/areas(\/|$)/.test(location.pathname) ? 'areas' :
       'overview')
    : (attemptIdFromRoute ? 'quiz' : null)

  function go(path: string) {
    setShowPicker(false)
    navigate(path)
  }

  return (
    <aside className="sidebar">
      <button className="sidebar__logo-btn" onClick={() => go('/')}>
        <img src="/logo.png" alt="StudyBuddy" className="sidebar__logo-img" />
      </button>

      {/* Studier */}
      <div>
        <div className="sidebar__section-label">Studier</div>
        <nav className="sidebar__nav">
          <button className={'nav-item' + (activePage === 'courses' ? ' active' : '')} onClick={() => go('/')}>
            <span className="nav-item__icon"><Icon name="book" size={15} /></span>
            Mina kurser
          </button>

          <button className={'nav-item' + (activePage === 'results' ? ' active' : '')} onClick={() => go('/results')}>
            <span className="nav-item__icon"><Icon name="stats" size={15} /></span>
            Resultat
          </button>
        </nav>
      </div>

      {/* Contextual course section */}
      {activeCourseId && contextCourse && (
        <div className="sidebar__context">
          <div className="sidebar__context-name">{contextCourse.name.toUpperCase()}</div>
          <nav className="sidebar__sub-nav">
            <button
              className={'sub-nav-item' + (activeSub === 'overview' ? ' active' : '')}
              onClick={() => go(`/courses/${activeCourseId}`)}
            >
              Översikt
            </button>
            <button
              className={'sub-nav-item' + (activeSub === 'material' ? ' active' : '')}
              onClick={() => go(`/courses/${activeCourseId}/material`)}
            >
              Material
              {contextMaterials != null && (
                <span className="sub-nav-item__count">{contextMaterials.length}</span>
              )}
            </button>
            <button
              className={'sub-nav-item' + (activeSub === 'areas' ? ' active' : '')}
              onClick={() => go(`/courses/${activeCourseId}/areas`)}
            >
              Områden
              {contextConcepts != null && (
                <span className="sub-nav-item__count">{contextConcepts.length}</span>
              )}
            </button>
            <button
              className={'sub-nav-item' + (activeSub === 'quiz' ? ' active' : '')}
              onClick={() => go(`/courses/${activeCourseId}/quiz`)}
            >
              Quiz
              {contextCourse.quizzes != null && (
                <span className="sub-nav-item__count">{contextCourse.quizzes.length}</span>
              )}
            </button>
            <button className="sub-nav-item sub-nav-item--disabled" disabled>
              Fråga AI
              <span className="sub-nav-item__badge">Snart</span>
            </button>
          </nav>
        </div>
      )}

      {/* Loading state: on course route but data not yet in */}
      {activeCourseId && !contextCourse && (
        <div className="sidebar__context">
          <div className="loading-line" style={{ width: 120, height: 11, marginBottom: 10 }} />
          <div style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
            {[1, 2, 3, 4].map(i => <div key={i} className="loading-line" style={{ height: 28, borderRadius: 6 }} />)}
          </div>
        </div>
      )}

      {/* Picker for multi-course material nav (legacy) */}
      {showPicker && courses && courses.length > 1 && (
        <div className="sidebar__picker">
          {courses.map(c => (
            <button key={c.id} className="sidebar__picker-item"
              onClick={() => { setShowPicker(false); navigate(`/courses/${c.id}/material`) }}>
              {c.name}
            </button>
          ))}
        </div>
      )}

      {/* Konto */}
      <div>
        <div className="sidebar__section-label">Konto</div>
        <nav className="sidebar__nav">
          <button
            className={'nav-item' + (activePage === 'settings' ? ' active' : '')}
            onClick={() => go('/settings')}
          >
            <span className="nav-item__icon"><Icon name="settings" size={15} /></span>
            Inställningar
          </button>
        </nav>
      </div>

      <div className="sidebar__profile">
        <div className="avatar">KO</div>
        <div>
          <div className="profile__name">Klas Olsson</div>
          <div className="profile__sub">.NET-utbildning</div>
        </div>
      </div>
    </aside>
  )
}
