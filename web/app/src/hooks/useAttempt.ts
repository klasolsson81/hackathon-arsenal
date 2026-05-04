import { useQuery, useMutation } from '@tanstack/react-query'
import { api } from '@/lib/api'
import type { AttemptDto, AnswerResultDto, SimpleExplanationDto, SubmitAnswerInput } from '@/types/api'

export function useAttempt(id: string) {
  return useQuery({
    queryKey: ['attempts', id],
    queryFn: () => api<AttemptDto>(`/attempts/${id}`),
    enabled: !!id,
  })
}

export function useSubmitAnswer(attemptId: string) {
  return useMutation({
    mutationFn: (input: SubmitAnswerInput) =>
      api<AnswerResultDto>(`/attempts/${attemptId}/answers`, {
        method: 'POST',
        body: JSON.stringify(input),
      }),
  })
}

export function useExplainSimple(questionId: string) {
  return useMutation({
    mutationFn: (selectedOptionIndex: number) =>
      api<SimpleExplanationDto>(`/questions/${questionId}/explain`, {
        method: 'POST',
        body: JSON.stringify({ selectedOptionIndex }),
      }),
  })
}
