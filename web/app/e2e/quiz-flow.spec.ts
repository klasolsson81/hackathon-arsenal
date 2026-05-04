import { test, expect } from '@playwright/test'

test.describe('Quiz-flöde', () => {
  test('startar quiz på seedad kurs — svarar på en fråga och ser feedback', async ({ page }) => {
    // Hämta seedad kurs via API
    const coursesRes = await page.request.get('http://localhost:5095/api/courses')
    const courses = await coursesRes.json() as Array<{ id: string; name: string }>
    const seeded = courses.find(c => c.name === 'ASP.NET Core Web API')
    expect(seeded).toBeDefined()

    // Starta attempt via API
    const attemptRes = await page.request.post(`http://localhost:5095/api/courses/${seeded!.id}/attempts`)
    expect(attemptRes.ok()).toBeTruthy()
    const attempt = await attemptRes.json() as { id: string; questions: unknown[] }
    expect(attempt.questions.length).toBeGreaterThan(0)

    // Navigera till quizet
    await page.goto(`/attempts/${attempt.id}`)
    await page.waitForLoadState('networkidle')

    // "Fråga 1 av N" ska synas
    await expect(page.getByText(/Fråga 1 av \d+/)).toBeVisible()

    // Progress-bar finns
    await expect(page.locator('.quiz-progress')).toBeVisible()

    // Klicka första svarsalternativet
    const options = page.locator('.opt')
    await expect(options).not.toHaveCount(0)
    await options.first().click()

    // "Svara"-knappen är nu aktiv — klicka
    const svaraBtn = page.getByRole('button', { name: 'Svara' })
    await expect(svaraBtn).toBeEnabled()
    await svaraBtn.click()

    // Feedback visas (oavsett rätt/fel)
    await expect(page.locator('.feedback')).toBeVisible()

    // "Nästa fråga" eller "Se resultat" ska synas
    await expect(page.getByRole('button', { name: /Nästa fråga|Se resultat/ })).toBeVisible()
  })
})
