import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { api, ApiError } from '@/lib/api'
import type { CourseDto, CourseDetailDto, CourseProgressDto, CreateCourseInput, AddMaterialInput, AddYoutubeMaterialInput, AddGithubMaterialInput, AttemptDto, MaterialSummaryDto } from '@/types/api'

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

export function useAddYoutubeMaterial(courseId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (input: AddYoutubeMaterialInput) =>
      api<{ quizId: string }>(`/courses/${courseId}/materials/youtube`, {
        method: 'POST',
        body: JSON.stringify(input),
      }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['courses', courseId] }),
  })
}

export function useAddGithubMaterial(courseId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (input: AddGithubMaterialInput) =>
      api<{ quizId: string }>(`/courses/${courseId}/materials/github`, {
        method: 'POST',
        body: JSON.stringify(input),
      }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['courses', courseId] }),
  })
}

export function useAddPdfMaterial(courseId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: async ({ file }: { file: File }) => {
      const form = new FormData()
      form.append('file', file)
      const res = await fetch(`/api/courses/${courseId}/materials/pdf`, {
        method: 'POST',
        body: form,
      })
      if (!res.ok) {
        const data = await res.json().catch(() => ({ code: 'UNKNOWN', message: res.statusText }))
        throw new ApiError(res.status, data.code ?? 'UNKNOWN', data.message ?? res.statusText)
      }
      return res.json() as Promise<{ quizId: string }>
    },
    onSuccess: () => qc.invalidateQueries({ queryKey: ['courses', courseId] }),
  })
}

export function useMaterials(courseId: string) {
  return useQuery({
    queryKey: ['courses', courseId, 'materials'],
    queryFn: () => api<MaterialSummaryDto[]>(`/courses/${courseId}/materials`),
    enabled: !!courseId,
  })
}

export function useDeleteMaterial(courseId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (materialId: string) =>
      api<void>(`/courses/${courseId}/materials/${materialId}`, { method: 'DELETE' }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['courses', courseId, 'materials'] })
      qc.invalidateQueries({ queryKey: ['courses', courseId] })
    },
  })
}

export function useCourseProgress(courseId: string) {
  return useQuery({
    queryKey: ['courses', courseId, 'progress'],
    queryFn: () => api<CourseProgressDto>(`/courses/${courseId}/progress`),
    enabled: !!courseId,
  })
}

export function useStartAttempt(courseId: string) {
  return useMutation({
    mutationFn: () =>
      api<AttemptDto>(`/courses/${courseId}/attempts`, { method: 'POST' }),
  })
}
