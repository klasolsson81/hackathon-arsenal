window.SB_DATA = {
  user: { name: "Klas Bergström", role: ".NET-utvecklare under utbildning", since: "Vol. III · 2026" },
  courses: [
    {
      id: "aspnet",
      title: "ASP.NET Core Web API",
      subtitle: "Backend · HTTP · Routing",
      questions: 48,
      mastery: 92,
      lastActivity: "senast: 2 timmar sedan",
      readyForExam: true,
      issue: "Nº 14"
    },
    {
      id: "clean",
      title: "Clean Architecture",
      subtitle: "Patterns · Dependency Inversion",
      questions: 32,
      mastery: 64,
      lastActivity: "senast: igår, 21:14",
      readyForExam: false,
      issue: "Nº 12"
    },
    {
      id: "react",
      title: "React med TypeScript",
      subtitle: "Hooks · Generics · Komponenter",
      questions: 27,
      mastery: 41,
      lastActivity: "senast: 3 dagar sedan",
      readyForExam: false,
      issue: "Nº 09"
    }
  ],
  existingQuestions: [
    { tag: "HTTP", body: "Vilken HTTP-verb används för att uppdatera en delmängd av en resurs utan att ersätta hela representationen?", level: "medel" },
    { tag: "Routing", body: "Hur skiljer sig attribute routing från convention-based routing i ASP.NET Core?", level: "medel" },
    { tag: "DI", body: "Vad är skillnaden mellan AddSingleton, AddScoped och AddTransient i en Web API-livstidshantering?", level: "svår" },
    { tag: "Status", body: "När är 202 Accepted en lämpligare respons än 200 OK?", level: "lätt" },
    { tag: "Middleware", body: "Förklara ordningen i pipelinen — var placeras autentisering relativt CORS?", level: "svår" },
    { tag: "Modell", body: "Hur använder man [FromBody] och [FromQuery] i samma action-metod?", level: "medel" },
    { tag: "Validation", body: "Vilka fördelar har FluentValidation jämfört med data annotations?", level: "medel" }
  ],
  quiz: {
    course: "ASP.NET Core Web API",
    section: "Kapitel III · HTTP-verb & idempotens",
    total: 8,
    current: 4,
    questionNum: "04",
    text: "Vilket av följande verb är idempotent men inte säkert?",
    code: null,
    options: [
      { letter: "A", body: "GET — eftersom det varken förändrar resursen eller har sidoeffekter." },
      { letter: "B", body: "POST — eftersom upprepade anrop alltid skapar nya resurser." },
      { letter: "C", body: "PUT — eftersom samma anrop upprepat ger samma sluttillstånd." },
      { letter: "D", body: "PATCH — eftersom det alltid returnerar samma response-status." }
    ],
    correctIndex: 2,
    explanation: "PUT är idempotent: oavsett hur många gånger du skickar samma request blir resursen i samma sluttillstånd. Men det är inte säkert i HTTP-mening — det modifierar serverns tillstånd. GET är både säkert och idempotent. POST är varken eller. PATCH är teoretiskt inte garanterat idempotent.",
    explanationSimple: "Idempotent = samma resultat varje gång. Säker = ändrar inget. PUT ändrar saker, men slutresultatet blir alltid likadant."
  },
  completion: {
    course: "ASP.NET Core Web API",
    correct: 7,
    total: 8,
    masteryBefore: 84,
    masteryAfter: 92,
    streak: 14,
    minutes: 23,
    verdict: "ready",
    breakdown: [
      { num: "01", q: "Vilken statuskod returnerar ett lyckat POST som skapar resurs?", topic: "HTTP", correct: true },
      { num: "02", q: "Skillnaden mellan AddScoped och AddTransient.", topic: "DI", correct: true },
      { num: "03", q: "Var i middleware-pipelinen ska autentisering ligga?", topic: "Middleware", correct: true },
      { num: "04", q: "Vilket verb är idempotent men inte säkert?", topic: "HTTP", correct: true },
      { num: "05", q: "[FromBody] vs [FromQuery] i samma action.", topic: "Modell", correct: false },
      { num: "06", q: "Vad gör services.AddControllers().AddNewtonsoftJson()?", topic: "Setup", correct: true },
      { num: "07", q: "När använder man IActionResult vs ActionResult<T>?", topic: "Returns", correct: true },
      { num: "08", q: "Beskriv idempotens för DELETE.", topic: "HTTP", correct: true }
    ]
  }
};
