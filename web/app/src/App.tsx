import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { BrowserRouter, Routes, Route } from 'react-router-dom'
import { Sidebar } from './components/Sidebar'
import CoursesPage from './pages/CoursesPage'
import CourseDashboardPage from './pages/CourseDashboardPage'
import MaterialPage from './pages/MaterialPage'
import QuizListPage from './pages/QuizListPage'
import AreasPage from './pages/AreasPage'
import ConceptDetailPage from './pages/ConceptDetailPage'
import QuizPage from './pages/QuizPage'
import ResultsPage from './pages/ResultsPage'
import SettingsPage from './pages/SettingsPage'

const queryClient = new QueryClient({
  defaultOptions: {
    queries: { staleTime: 30_000, retry: 1 },
  },
})

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <div className="app">
          <Sidebar />
          <main className="content">
            <div className="content__inner">
              <Routes>
                <Route path="/" element={<CoursesPage />} />
                <Route path="/courses/:courseId" element={<CourseDashboardPage />} />
                <Route path="/courses/:courseId/material" element={<MaterialPage />} />
                <Route path="/courses/:courseId/quiz" element={<QuizListPage />} />
                <Route path="/courses/:courseId/areas" element={<AreasPage />} />
                <Route path="/courses/:courseId/areas/:conceptId" element={<ConceptDetailPage />} />
                <Route path="/attempts/:attemptId" element={<QuizPage />} />
                <Route path="/results" element={<ResultsPage />} />
                <Route path="/settings" element={<SettingsPage />} />
              </Routes>
            </div>
          </main>
        </div>
      </BrowserRouter>
    </QueryClientProvider>
  )
}
