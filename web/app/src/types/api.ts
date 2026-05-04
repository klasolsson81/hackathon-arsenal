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

export interface SubmitAnswerInput {
  questionId: string
  selectedOptionIndex: number
}

export interface ApiError {
  code: string
  message: string
}
