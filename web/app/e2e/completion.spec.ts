import { test, expect } from '@playwright/test'

test.describe('Quiz-slutföring', () => {
  test('slutför alla frågor — completion-sidan visar score och verdict', async ({ page }) => {
    // Hämta seedad kurs
    const coursesRes = await page.request.get('http://localhost:5095/api/courses')
    const courses = await coursesRes.json() as Array<{ id: string; name: string }>
    const seeded = courses.find(c => c.name === 'ASP.NET Core Web API')
    expect(seeded).toBeDefined()

    // Starta attempt
    const attemptRes = await page.request.post(`http://localhost:5095/api/courses/${seeded!.id}/attempts`)
    const attempt = await attemptRes.json() as { id: string; questions: Array<{ id: string }> }

    await page.goto(`/attempts/${attempt.id}`)
    await page.waitForLoadState('networkidle')

    const totalQuestions = attempt.questions.length

    for (let i = 0; i < totalQuestions; i++) {
      // Vänta på att frågan är klar att svara på
      await expect(page.locator('.quiz-question')).toBeVisible()
      await expect(page.locator('.opt').first()).toBeVisible()

      // Klicka första alternativet
      await page.locator('.opt').first().click()
      await expect(page.locator('.opt').first()).toHaveAttribute('aria-pressed', 'true')

      // Vänta på att "Svara" är aktivt och klicka
      const svaraBtn = page.getByRole('button', { name: 'Svara' })
      await expect(svaraBtn).toBeEnabled()
      await svaraBtn.click()

      // Vänta på feedback — 30s timeout för att hantera API-latens
      await expect(page.locator('.feedback')).toBeVisible({ timeout: 30000 })

      if (i === totalQuestions - 1) {
        await page.getByRole('button', { name: 'Se resultat' }).click()
      } else {
        const nextBtn = page.getByRole('button', { name: /Nästa fråga/ })
        await expect(nextBtn).toBeVisible()
        await nextBtn.click()
        // Vänta på att feedback försvinner (ny fråga laddad)
        await expect(page.locator('.feedback')).not.toBeVisible({ timeout: 5000 })
      }
    }

    // Completion-vy
    await expect(page.getByRole('heading', { name: 'Klar!' })).toBeVisible({ timeout: 10000 })
    await expect(page.locator('.complete-hero')).toBeVisible()
    await expect(page.locator('.verdict')).toBeVisible()
    await expect(page.getByText(/totalt/)).toBeVisible()
  })
})
