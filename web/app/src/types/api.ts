export interface CourseDto {
  id: string
  name: string
  masteryPercentage: number
  questionCount: number
}

export interface QuizSummaryDto {
  id: string
  generatedAt: string
  questionCount: number
}

export interface CourseDetailDto extends CourseDto {
  quizzes: QuizSummaryDto[]
}

export interface QuestionDto {
  id: string
  text: string
  options: string[]
  correctOptionIndex: number
  explanation: string
}

export interface AttemptDto {
  id: string
  courseId: string
  questions: QuestionDto[]
}

export interface AnswerResultDto {
  isCorrect: boolean
  explanation: string
  newMasteryPercentage: number
}

export interface SimpleExplanationDto {
  explanation: string
}

export interface CreateCourseInput {
  name: string
}

export interface AddMaterialInput {
  type: 'Text' | 'PDF'
  content: string
}

export interface AddYoutubeMaterialInput {
  youtubeUrl: string
}

export interface AddGithubMaterialInput {
  repoUrl: string
}

export interface MaterialAddedDto {
  materialId: string
  fileName: string
  type: string
  contentLength: number
}

export interface GenerateQuizDto {
  quizId: string
  questionCount: number
}

export interface SubmitAnswerInput {
  questionId: string
  selectedOptionIndex: number
}

export interface CourseProgressDto {
  totalQuestions: number
  attempted: number
  correct: number
  masteryPercent: number
  streak: number
  readiness: 'redo' | 'fortsätt plugga'
}

export interface MaterialSummaryDto {
  id: string
  fileName: string
  materialType: 'Text' | 'PDF' | 'YouTube' | 'GitHub'
  createdAt: string
  questionCount: number
}

export interface CourseOverviewDto {
  summary: string | null
  weakestConceptName: string | null
  weakestConceptMastery: number | null
  strongestConceptName: string | null
  strongestConceptMastery: number | null
  recommendation: string | null
}

export type ConceptStatus = 'untested' | 'weak' | 'ok' | 'strong'

export interface ConceptMasteryDto {
  id: string
  name: string
  questionCount: number
  correctAnswers: number
  totalAnswers: number
  masteryPercent: number
  status: ConceptStatus
}

export interface ExerciseStartedDto {
  quizId: string
  questionCount: number
  conceptName: string
}

export interface ApiError {
  code: string
  message: string
}

export interface ConceptMaterialDto {
  id: string
  fileName: string
  materialType: 'Text' | 'PDF' | 'YouTube' | 'GitHub'
  createdAt: string
}

export interface ConceptMasteryDetailDto {
  questionCount: number
  correctAnswers: number
  totalAnswers: number
  masteryPercent: number
  status: ConceptStatus
}

export interface ConceptDetailDto {
  id: string
  name: string
  explanation: string | null
  keyPoints: string[] | null
  materials: ConceptMaterialDto[]
  mastery: ConceptMasteryDetailDto
}
