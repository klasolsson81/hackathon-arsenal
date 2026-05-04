import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { BrowserRouter, Routes, Route } from 'react-router-dom'
import { Sidebar } from './components/Sidebar'
import CoursesPage from './pages/CoursesPage'
import CourseInputPage from './pages/CourseInputPage'
import QuizPage from './pages/QuizPage'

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
                <Route path="/courses/:courseId" element={<CourseInputPage />} />
                <Route path="/attempts/:attemptId" element={<QuizPage />} />
              </Routes>
            </div>
          </main>
        </div>
      </BrowserRouter>
    </QueryClientProvider>
  )
}
