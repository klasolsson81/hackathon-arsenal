/* global React, ReactDOM */
const { useState, useEffect, useRef } = React;
const D = window.SB_DATA;

// ───────── Icons (inline SVG) ─────────
const Icon = ({ name, size = 16 }) => {
  const stroke = "currentColor";
  const sw = 1.5;
  const common = { width: size, height: size, viewBox: "0 0 24 24", fill: "none", stroke, strokeWidth: sw, strokeLinecap: "round", strokeLinejoin: "round" };
  switch (name) {
    case "book": return <svg {...common}><path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"/><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"/></svg>;
    case "plus": return <svg {...common}><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>;
    case "play": return <svg {...common}><polygon points="5 3 19 12 5 21 5 3" fill="currentColor"/></svg>;
    case "stats": return <svg {...common}><line x1="18" y1="20" x2="18" y2="10"/><line x1="12" y1="20" x2="12" y2="4"/><line x1="6"  y1="20" x2="6"  y2="14"/></svg>;
    case "settings": return <svg {...common}><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-4 0v-.09a1.65 1.65 0 0 0-1-1.51 1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 0 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1 0-4h.09a1.65 1.65 0 0 0 1.51-1 1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 0 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1z"/></svg>;
    case "arrow-right": return <svg {...common}><line x1="5" y1="12" x2="19" y2="12"/><polyline points="12 5 19 12 12 19"/></svg>;
    case "arrow-left":  return <svg {...common}><line x1="19" y1="12" x2="5" y2="12"/><polyline points="12 19 5 12 12 5"/></svg>;
    case "chevron-right": return <svg {...common}><polyline points="9 18 15 12 9 6"/></svg>;
    case "check": return <svg {...common}><polyline points="20 6 9 17 4 12"/></svg>;
    case "x": return <svg {...common}><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>;
    case "text": return <svg {...common}><polyline points="4 7 4 4 20 4 20 7"/><line x1="9" y1="20" x2="15" y2="20"/><line x1="12" y1="4" x2="12" y2="20"/></svg>;
    case "pdf": return <svg {...common}><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>;
    case "youtube": return <svg {...common}><path d="M22.54 6.42a2.78 2.78 0 0 0-1.94-2C18.88 4 12 4 12 4s-6.88 0-8.6.46a2.78 2.78 0 0 0-1.94 2A29 29 0 0 0 1 11.75a29 29 0 0 0 .46 5.33A2.78 2.78 0 0 0 3.4 19c1.72.46 8.6.46 8.6.46s6.88 0 8.6-.46a2.78 2.78 0 0 0 1.94-2 29 29 0 0 0 .46-5.25 29 29 0 0 0-.46-5.33z"/><polygon points="9.75 15.02 15.5 11.75 9.75 8.48 9.75 15.02" fill="currentColor"/></svg>;
    case "github": return <svg {...common}><path d="M9 19c-5 1.5-5-2.5-7-3m14 6v-3.87a3.37 3.37 0 0 0-.94-2.61c3.14-.35 6.44-1.54 6.44-7A5.44 5.44 0 0 0 20 4.77 5.07 5.07 0 0 0 19.91 1S18.73.65 16 2.48a13.38 13.38 0 0 0-7 0C6.27.65 5.09 1 5.09 1A5.07 5.07 0 0 0 5 4.77a5.44 5.44 0 0 0-1.5 3.78c0 5.42 3.3 6.61 6.44 7A3.37 3.37 0 0 0 9 18.13V22"/></svg>;
    case "upload": return <svg {...common}><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>;
    case "sparkle": return <svg {...common}><path d="M12 3v3M12 18v3M3 12h3M18 12h3M5.6 5.6l2.1 2.1M16.3 16.3l2.1 2.1M5.6 18.4l2.1-2.1M16.3 7.7l2.1-2.1"/></svg>;
    default: return null;
  }
};

// ───────── Sidebar ─────────
function Sidebar({ page, setPage }) {
  const items = [
    { id: "courses", label: "Mina kurser", icon: "book" },
    { id: "input",   label: "Lägg till material", icon: "plus" },
    { id: "quiz",    label: "Quiz",     icon: "play" },
    { id: "done",    label: "Resultat", icon: "stats" }
  ];
  return (
    <aside className="sidebar">
      <div className="sidebar__logo">
        <div className="mark">S</div>
        <div className="name">StudyBuddy</div>
      </div>
      <div>
        <div className="sidebar__section-label">Studier</div>
        <nav className="sidebar__nav">
          {items.map(it => (
            <button
              key={it.id}
              className={"nav-item" + (page === it.id ? " active" : "")}
              onClick={() => setPage(it.id)}
            >
              <span className="nav-item__icon"><Icon name={it.icon} size={15} /></span>
              {it.label}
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
        <div className="avatar">KB</div>
        <div>
          <div className="profile__name">Klas Bergström</div>
          <div className="profile__sub">.NET-utbildning · T2</div>
        </div>
      </div>
    </aside>
  );
}

// ───────── Courses Page ─────────
function CoursesPage({ setPage }) {
  const [progress, setProgress] = useState(D.courses.map(() => 0));
  useEffect(() => {
    const t = setTimeout(() => setProgress(D.courses.map(c => c.mastery)), 220);
    return () => clearTimeout(t);
  }, []);

  const totalQuestions = D.courses.reduce((s, c) => s + c.questions, 0);
  const avgMastery = Math.round(D.courses.reduce((s, c) => s + c.mastery, 0) / D.courses.length);
  const ready = D.courses.filter(c => c.readyForExam).length;

  return (
    <div className="page">
      <header className="page-head reveal" data-d="1">
        <div>
          <div className="page-head__crumb">Studier <span className="sep">/</span> Översikt</div>
          <h1 className="page-head__title">Mina kurser</h1>
          <div className="page-head__sub">3 aktiva kurser · 14 dagars streak</div>
        </div>
        <div className="page-head__actions">
          <button className="btn btn--secondary"><Icon name="upload" size={14}/>Importera</button>
          <button className="btn btn--primary" onClick={() => setPage("input")}>
            <Icon name="plus" size={14}/> Ny kurs
          </button>
        </div>
      </header>

      <section className="stats-strip reveal" data-d="2">
        <div className="stat">
          <div className="stat__label">Aktiva kurser</div>
          <div className="stat__value">{D.courses.length}</div>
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
          <div className="stat__value"><span className="accent">{ready}</span> <span style={{color:"var(--ink-4)", fontSize: 18}}>/ {D.courses.length}</span></div>
        </div>
      </section>

      <div className="subhead reveal" data-d="3">
        <div className="subhead__title">Aktiva kurser</div>
        <div className="subhead__meta">Sorterat efter senaste aktivitet</div>
      </div>

      <div className="courses-grid">
        {D.courses.map((c, i) => (
          <button
            key={c.id}
            className="course-card reveal"
            data-d={3 + Math.min(i, 2)}
            onClick={() => setPage("quiz")}
          >
            <div>
              <div className="course-card__title">{c.title}</div>
              <div className="course-card__sub">
                {c.subtitle} <span className="dot">·</span> {Math.round(c.questions * c.mastery / 100)} / {c.questions} frågor
              </div>
            </div>
            <div className="course-card__progress">
              <div className="progress-row">
                <span>Behärskning</span>
                <span className="pct">{c.mastery}%</span>
              </div>
              <div className={"progress-bar" + (c.mastery < 50 ? " muted" : "")}>
                <div
                  className="progress-bar__fill"
                  style={{ transform: `scaleX(${progress[i]/100})` }}
                />
              </div>
            </div>
            <div className="course-card__meta">
              {c.readyForExam
                ? <span className="badge">Redo för tentan</span>
                : <span style={{ fontSize: 12, color: "var(--ink-4)" }}>Pågående</span>
              }
              <span className="course-card__last">{c.lastActivity}</span>
            </div>
            <div className="course-card__chev"><Icon name="chevron-right" size={18}/></div>
          </button>
        ))}
      </div>
    </div>
  );
}

// ───────── Course Input Page ─────────
function CourseInputPage({ setPage }) {
  const [tab, setTab] = useState("text");
  const [title, setTitle] = useState("ASP.NET Core Web API — Kapitel IV");
  const [text, setText] = useState("");
  const ref = useRef(null);
  useEffect(() => { ref.current && ref.current.focus(); }, [tab]);
  const words = text.trim() ? text.trim().split(/\s+/).length : 0;
  const chars = text.length;

  const tabs = [
    { id: "text", label: "Text", icon: "text" },
    { id: "pdf", label: "PDF", icon: "pdf" },
    { id: "youtube", label: "YouTube", icon: "youtube" },
    { id: "github", label: "GitHub", icon: "github" }
  ];

  return (
    <div className="page">
      <header className="page-head reveal" data-d="1">
        <div>
          <div className="page-head__crumb">
            Mina kurser <span className="sep">/</span> ASP.NET Core Web API <span className="sep">/</span> Lägg till material
          </div>
          <h1 className="page-head__title">Lägg till material</h1>
          <div className="page-head__sub">Klistra in text, ladda upp en PDF eller länka in en källa — vi gör 6–12 frågor.</div>
        </div>
        <div className="page-head__actions">
          <button className="btn btn--ghost" onClick={() => setPage("courses")}>Avbryt</button>
        </div>
      </header>

      <div className="input-layout">
        <div>
          <div className="field-block reveal" data-d="2">
            <label className="field-label">Kurs</label>
            <input
              className="text-input"
              value={title}
              onChange={e => setTitle(e.target.value)}
            />
          </div>

          <div className="field-block reveal" data-d="3">
            <label className="field-label">Källtyp</label>
            <div className="tabs" role="tablist">
              {tabs.map(t => (
                <button
                  key={t.id}
                  className={"tab" + (tab === t.id ? " active" : "")}
                  onClick={() => setTab(t.id)}
                >
                  <span className="tab__icon"><Icon name={t.icon} size={13}/></span>
                  {t.label}
                </button>
              ))}
            </div>
          </div>

          <div className="field-block reveal" data-d="4">
            <label className="field-label">
              {tab === "text" && "Material"}
              {tab === "pdf" && "PDF-fil"}
              {tab === "youtube" && "YouTube-länk"}
              {tab === "github" && "GitHub-repo eller fil"}
            </label>

            {tab === "text" && (
              <React.Fragment>
                <textarea
                  ref={ref}
                  className="textarea"
                  value={text}
                  onChange={e => setText(e.target.value)}
                  placeholder="Klistra in föreläsningsanteckningar, ett kapitel ur kursboken, eller skriv själv. Minst ~200 ord ger bäst frågor."
                />
                <div className="field-help">Stödjer Markdown och vanlig text. Längre material = fler frågor.</div>
              </React.Fragment>
            )}
            {tab === "pdf" && (
              <div className="drop-zone">
                <div className="drop-zone__icon"><Icon name="upload" size={18}/></div>
                <div className="drop-zone__title">Dra och släpp PDF här</div>
                <div className="drop-zone__sub">eller klicka för att välja fil — max 25 MB</div>
              </div>
            )}
            {tab === "youtube" && (
              <React.Fragment>
                <input className="text-input" placeholder="https://youtube.com/watch?v=..." />
                <div className="field-help">Vi transkriberar videon och bygger frågor från innehållet.</div>
              </React.Fragment>
            )}
            {tab === "github" && (
              <React.Fragment>
                <input className="text-input" placeholder="https://github.com/owner/repo eller direkt fil-URL" />
                <div className="field-help">Vi läser README + valda filer och genererar tekniska frågor.</div>
              </React.Fragment>
            )}
          </div>

          <div className="input-foot reveal" data-d="5">
            <div className="input-foot__meta">
              {tab === "text" ? (
                <React.Fragment>
                  <span><strong>{words}</strong> ord</span>
                  <span><strong>{chars}</strong> tecken</span>
                  <span>~ <strong>{Math.max(0, Math.min(12, Math.floor(words / 40)))}</strong> frågor</span>
                </React.Fragment>
              ) : <span>Tillagt material genererar 6–12 nya frågor</span>}
            </div>
            <div style={{ display: "flex", gap: 8 }}>
              <button className="btn btn--secondary">Spara utkast</button>
              <button
                className="btn btn--primary btn--lg"
                disabled={tab === "text" && words < 20}
                onClick={() => setPage("quiz")}
              >
                <Icon name="sparkle" size={14}/>
                Generera quiz
              </button>
            </div>
          </div>
        </div>

        <aside className="reveal" data-d="3">
          <div className="panel">
            <div className="panel__head">
              <span className="panel__title">Befintliga frågor</span>
              <span className="panel__count">{D.existingQuestions.length}</span>
            </div>
            <div className="panel__body">
              {D.existingQuestions.map((q, i) => (
                <div key={i} className="q-item">
                  <div className="q-item__body">{q.body}</div>
                  <div className={"q-item__tag" + (q.level === "svår" ? " hard" : "")}>{q.tag}</div>
                </div>
              ))}
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
}

// ───────── Quiz Page ─────────
function QuizPage({ setPage }) {
  const q = D.quiz;
  const [picked, setPicked] = useState(null);
  const [submitted, setSubmitted] = useState(false);
  const [simple, setSimple] = useState(false);

  const correct = picked === q.correctIndex;
  const pct = Math.round(((q.current - 1) / q.total) * 100);
  const pctAfter = Math.round((q.current / q.total) * 100);

  return (
    <div className="page">
      <header className="page-head reveal" data-d="1">
        <div>
          <div className="page-head__crumb">
            Mina kurser <span className="sep">/</span> {q.course} <span className="sep">/</span> Quiz
          </div>
          <h1 className="page-head__title">{q.course}</h1>
          <div className="page-head__sub">{q.section}</div>
        </div>
        <div className="page-head__actions">
          <button className="btn btn--ghost" onClick={() => setPage("courses")}>
            <Icon name="x" size={14}/> Avbryt
          </button>
        </div>
      </header>

      <div className="quiz-wrap">
        <div className="quiz-top reveal" data-d="2">
          <div className="quiz-top__row">
            <span className="quiz-top__label">Fråga {q.current} av {q.total}</span>
            <span className="quiz-top__meta">{submitted ? pctAfter : pct}% klart</span>
          </div>
          <div className="quiz-progress">
            <div className="quiz-progress__fill" style={{ width: (submitted ? pctAfter : pct) + "%" }}/>
          </div>
        </div>

        <h2 className="quiz-question reveal" data-d="3">{q.text}</h2>

        <div className="quiz-options">
          {q.options.map((o, i) => {
            let cls = "opt reveal";
            if (submitted) {
              if (i === q.correctIndex) cls += " correct";
              else if (i === picked) cls += " incorrect";
              else cls += " dim";
            } else if (picked === i) cls += " selected";
            return (
              <button
                key={o.letter}
                className={cls}
                data-d={3 + Math.min(i, 2)}
                disabled={submitted}
                onClick={() => !submitted && setPicked(i)}
              >
                <div className="opt__letter">{o.letter}</div>
                <div className="opt__body">{o.body}</div>
                <div className="opt__tick">
                  {submitted && i === q.correctIndex && <Icon name="check" size={14}/>}
                  {submitted && i === picked && i !== q.correctIndex && <Icon name="x" size={14}/>}
                  {!submitted && picked === i && <Icon name="check" size={14}/>}
                </div>
              </button>
            );
          })}
        </div>

        {submitted && (
          <div className={"feedback " + (correct ? "correct" : "wrong")}>
            <div className="feedback__head">
              <span className={"feedback__verdict " + (correct ? "right" : "miss")}>
                {correct
                  ? <React.Fragment><Icon name="check" size={14}/> Rätt svar</React.Fragment>
                  : <React.Fragment><Icon name="x" size={14}/> Inte riktigt — rätt svar är {q.options[q.correctIndex].letter}</React.Fragment>
                }
              </span>
              <button className="btn--link" onClick={() => setSimple(s => !s)}>
                {simple ? "Visa originalförklaringen" : "Förklara enklare"}
              </button>
            </div>
            <p className="feedback__body">{simple ? q.explanationSimple : q.explanation}</p>
          </div>
        )}

        <div className="quiz-actions">
          <button className="btn btn--ghost" disabled={q.current <= 1}>
            <Icon name="arrow-left" size={14}/> Föregående
          </button>
          {!submitted ? (
            <button
              className="btn btn--primary btn--lg"
              disabled={picked === null}
              onClick={() => setSubmitted(true)}
            >
              Svara
            </button>
          ) : (
            <button className="btn btn--primary btn--lg" onClick={() => setPage("done")}>
              Nästa fråga <Icon name="arrow-right" size={14}/>
            </button>
          )}
        </div>
      </div>
    </div>
  );
}

// ───────── Completion Page ─────────
function CompletionPage({ setPage }) {
  const c = D.completion;
  const [bar, setBar] = useState(0);
  useEffect(() => {
    const t = setTimeout(() => setBar(c.masteryAfter), 220);
    return () => clearTimeout(t);
  }, [c.masteryAfter]);

  const ready = c.verdict === "ready";

  return (
    <div className="page">
      <header className="page-head reveal" data-d="1">
        <div>
          <div className="page-head__crumb">
            Mina kurser <span className="sep">/</span> {c.course} <span className="sep">/</span> Resultat
          </div>
          <h1 className="page-head__title">Klar!</h1>
          <div className="page-head__sub">Kapitel III · HTTP-verb & idempotens · {c.minutes} minuter</div>
        </div>
        <div className="page-head__actions">
          <button className="btn btn--ghost" onClick={() => setPage("courses")}>
            <Icon name="arrow-left" size={14}/> Tillbaka
          </button>
        </div>
      </header>

      <div className="complete-wrap">
        <section className="complete-hero reveal" data-d="2">
          <div className="complete-hero__score">
            <span>{c.correct}</span>
            <span className="slash">/</span>
            <span className="of">{c.total}</span>
          </div>
          <div className="complete-hero__right">
            <div className="complete-hero__eyebrow">Resultat — {c.course}</div>
            <div className="complete-hero__title">{c.correct} av {c.total} rätt på första försöket</div>
            <div className="complete-hero__sub">
              {ready
                ? "Du ligger över tentans tröskel — bra jobbat."
                : "Lite kvar till tentans tröskel."}
            </div>
          </div>
        </section>

        <div className="card reveal" data-d="3" style={{ marginTop: 24 }}>
          <div className="card__head">
            <span className="card__label">Behärskning</span>
            <span className="card__delta">+{c.masteryAfter - c.masteryBefore}% sedan i fredags</span>
          </div>
          <div className="card__value-row">
            <div className="card__value">{c.masteryAfter}<span className="pc">%</span></div>
            <span className="card__threshold">Tröskel för tentan: <strong style={{ color: "var(--ink-2)" }}>85%</strong></span>
          </div>
          <div className="mastery-bar">
            <div className="mastery-bar__fill" style={{ width: bar + "%" }}/>
            <div className="mastery-bar__threshold" style={{ left: "85%" }}/>
          </div>
        </div>

        <div className={"verdict reveal " + (ready ? "go" : "")} data-d="4">
          <div className="verdict__icon">{ready ? "✓" : "·"}</div>
          <div>
            <div className="verdict__title">
              {ready ? "Du är redo för tentan" : "Fortsätt plugga — du är 70% där"}
            </div>
            <p className="verdict__body">
              {ready
                ? "Behärskning ligger på 92% och du har klarat tre kapitel i rad. Vi rekommenderar en lugn repetition imorgon och inget mer ikväll."
                : "Du missade en fråga om FromBody/FromQuery. Kör om kapitlet om modellbindning innan du går vidare."}
            </p>
          </div>
        </div>

        <section className="breakdown reveal" data-d="5">
          <div className="subhead">
            <div className="subhead__title">Detaljerad genomgång</div>
            <div className="subhead__meta">{c.correct} rätt · {c.total - c.correct} fel</div>
          </div>
          <div className="breakdown__list">
            {c.breakdown.map(row => (
              <div key={row.num} className="breakdown__row">
                <div className="bd-num">{row.num}</div>
                <div className="bd-q">{row.q}</div>
                <div className="bd-topic">{row.topic}</div>
                <div className={"bd-result " + (row.correct ? "right" : "wrong")}>
                  {row.correct ? <React.Fragment><Icon name="check" size={12}/> Rätt</React.Fragment> : <React.Fragment><Icon name="x" size={12}/> Fel</React.Fragment>}
                </div>
              </div>
            ))}
          </div>
        </section>

        <div className="complete-foot">
          <button className="btn btn--secondary btn--lg" onClick={() => setPage("quiz")}>
            <Icon name="play" size={13}/> Gör om
          </button>
          <button className="btn btn--primary btn--lg" onClick={() => setPage("courses")}>
            Tillbaka till kurser <Icon name="arrow-right" size={14}/>
          </button>
        </div>
      </div>
    </div>
  );
}

// ───────── App ─────────
function App() {
  const [page, setPage] = useState("courses");
  const [entered, setEntered] = useState(false);

  useEffect(() => {
    setEntered(false);
    const t = setTimeout(() => setEntered(true), 30);
    return () => clearTimeout(t);
  }, [page]);

  useEffect(() => { window.scrollTo({ top: 0, behavior: "instant" }); }, [page]);

  const Page =
    page === "courses" ? CoursesPage :
    page === "input"   ? CourseInputPage :
    page === "quiz"    ? QuizPage :
    CompletionPage;

  const screenLabel =
    page === "courses" ? "01 Mina kurser" :
    page === "input"   ? "02 Lägg till material" :
    page === "quiz"    ? "03 Quiz" :
                         "04 Resultat";

  return (
    <div className="app">
      <Sidebar page={page} setPage={setPage}/>
      <main className={"content " + (entered ? "in" : "")} data-screen-label={screenLabel}>
        <div className="content__inner">
          <Page setPage={setPage}/>
        </div>
      </main>
    </div>
  );
}

ReactDOM.createRoot(document.getElementById("root")).render(<App />);
