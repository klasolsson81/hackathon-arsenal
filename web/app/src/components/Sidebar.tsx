import { useLocation, useNavigate } from 'react-router-dom'
import { Icon } from './Icon'

export function Sidebar() {
  const location = useLocation()
  const navigate = useNavigate()

  const activePage =
    location.pathname === '/' ? 'courses' :
    location.pathname.startsWith('/courses/') ? 'input' :
    location.pathname.startsWith('/attempts/') ? 'quiz' :
    'courses'

  const studyItems = [
    { id: 'courses', label: 'Mina kurser',      icon: 'book'  as const, action: () => navigate('/') },
    { id: 'input',   label: 'Lägg till material', icon: 'plus' as const, action: () => navigate('/') },
    { id: 'quiz',    label: 'Quiz',               icon: 'play' as const, action: () => {} },
    { id: 'done',    label: 'Resultat',            icon: 'stats' as const, action: () => {} },
  ]

  return (
    <aside className="sidebar">
      <div className="sidebar__logo">
        <div className="mark">S</div>
        <div className="name">StudyBuddy</div>
      </div>

      <div>
        <div className="sidebar__section-label">Studier</div>
        <nav className="sidebar__nav">
          {studyItems.map(item => (
            <button
              key={item.id}
              className={'nav-item' + (activePage === item.id ? ' active' : '')}
              onClick={item.action}
            >
              <span className="nav-item__icon"><Icon name={item.icon} size={15} /></span>
              {item.label}
            </button>
          ))}
        </nav>
      </div>

      <div>
        <div className="sidebar__section-label">Konto</div>
        <nav className="sidebar__nav">
          <button className="nav-item">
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
