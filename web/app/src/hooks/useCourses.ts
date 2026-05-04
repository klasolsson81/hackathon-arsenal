import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { api } from '@/lib/api'
import type { CourseDto, CourseDetailDto, CreateCourseInput, AddMaterialInput, AttemptDto } from '@/types/api'

const COURSES_KEY = ['courses'] as const

export function useCourses() {
  return useQuery({
    queryKey: COURSES_KEY,
    queryFn: () => api<CourseDto[]>('/courses'),
  })
}

export function useCourse(id: string) {
  return useQuery({
    queryKey: ['courses', id],
    queryFn: () => api<CourseDetailDto>(`/courses/${id}`),
    enabled: !!id,
  })
}

export function useCreateCourse() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (input: CreateCourseInput) =>
      api<{ id: string }>('/courses', { method: 'POST', body: JSON.stringify(input) }),
    onSuccess: () => qc.invalidateQueries({ queryKey: COURSES_KEY }),
  })
}

export function useAddMaterial(courseId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (input: AddMaterialInput) =>
      api<{ quizId: string }>(`/courses/${courseId}/materials`, {
        method: 'POST',
        body: JSON.stringify(input),
      }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['courses', courseId] }),
  })
}

export function useStartAttempt(courseId: string) {
  return useMutation({
    mutationFn: () =>
      api<AttemptDto>(`/courses/${courseId}/attempts`, { method: 'POST' }),
  })
}
