import { useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { Icon } from './Icon'
import { useCourses } from '@/hooks/useCourses'

function getActiveAttemptId(): string | null {
  for (let i = 0; i < sessionStorage.length; i++) {
    const key = sessionStorage.key(i)
    if (key?.startsWith('quiz-progress-')) {
      try {
        const data = JSON.parse(sessionStorage.getItem(key) ?? '{}')
        if (!data.done) return key.replace('quiz-progress-', '')
      } catch { /* ignore */ }
    }
  }
  return null
}

export function Sidebar() {
  const location = useLocation()
  const navigate = useNavigate()
  const { data: courses } = useCourses()
  const [showPicker, setShowPicker] = useState(false)
  const activeAttemptId = getActiveAttemptId()

  const activePage =
    location.pathname === '/' ? 'courses' :
    location.pathname.startsWith('/courses/') ? 'input' :
    location.pathname.startsWith('/attempts/') ? 'quiz' :
    location.pathname === '/results' ? 'results' :
    location.pathname === '/settings' ? 'settings' :
    'courses'

  function handleMaterialNav() {
    if (!courses || courses.length === 0) {
      navigate('/')
      return
    }
    if (courses.length === 1) {
      navigate(`/courses/${courses[0].id}`)
    } else {
      setShowPicker(p => !p)
    }
  }

  function go(path: string) {
    setShowPicker(false)
    navigate(path)
  }

  return (
    <aside className="sidebar">
      <div className="sidebar__logo">
        <div className="mark">S</div>
        <div className="name">StudyBuddy</div>
      </div>

      <div>
        <div className="sidebar__section-label">Studier</div>
        <nav className="sidebar__nav">
          <button
            className={'nav-item' + (activePage === 'courses' ? ' active' : '')}
            onClick={() => go('/')}
          >
            <span className="nav-item__icon"><Icon name="book" size={15} /></span>
            Mina kurser
          </button>

          <button
            className={'nav-item' + (activePage === 'input' ? ' active' : '')}
            onClick={handleMaterialNav}
          >
            <span className="nav-item__icon"><Icon name="plus" size={15} /></span>
            Lägg till material
          </button>

          {showPicker && courses && courses.length > 1 && (
            <div className="sidebar__picker">
              {courses.map(c => (
                <button
                  key={c.id}
                  className="sidebar__picker-item"
                  onClick={() => { setShowPicker(false); navigate(`/courses/${c.id}`) }}
                >
                  {c.name}
                </button>
              ))}
            </div>
          )}

          {activeAttemptId && (
            <button
              className={'nav-item' + (activePage === 'quiz' ? ' active' : '')}
              onClick={() => go(`/attempts/${activeAttemptId}`)}
            >
              <span className="nav-item__icon"><Icon name="play" size={15} /></span>
              Quiz
              <span className="nav-item__dot" />
            </button>
          )}

          <button
            className={'nav-item' + (activePage === 'results' ? ' active' : '')}
            onClick={() => go('/results')}
          >
            <span className="nav-item__icon"><Icon name="stats" size={15} /></span>
            Resultat
          </button>
        </nav>
      </div>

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
