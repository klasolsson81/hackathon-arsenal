import { test, expect } from '@playwright/test'

test.describe('Quiz-flöde', () => {
  test('startar quiz på seedad kurs via dashboard och quiz-lista — svarar på en fråga och ser feedback', async ({ page }) => {
    // Hämta seedad kurs via API
    const coursesRes = await page.request.get('http://localhost:5095/api/courses')
    const courses = await coursesRes.json() as Array<{ id: string; name: string }>
    const seeded = courses.find(c => c.name === 'ASP.NET Core Web API')
    expect(seeded).toBeDefined()

    // Navigera till kursdashboarden
    await page.goto(`/courses/${seeded!.id}`)
    await page.waitForLoadState('networkidle')

    // Dashboard renderas korrekt
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible()

    // Klicka Quiz-kortet → QuizListPage
    await page.getByRole('link', { name: /Quiz/ }).first().click()
    await expect(page).toHaveURL(new RegExp(`/courses/${seeded!.id}/quiz`))
    await page.waitForLoadState('networkidle')

    // Klicka "Starta" på första quiz i listan
    const startBtn = page.getByRole('button', { name: 'Starta' }).first()
    await expect(startBtn).toBeVisible({ timeout: 10000 })
    await startBtn.click()

    // Navigeras till quiz-attempt
    await expect(page).toHaveURL(/\/attempts\//, { timeout: 15000 })
    await page.waitForLoadState('networkidle')

    // "Fråga 1 av N" ska synas
    await expect(page.getByText(/Fråga 1 av \d+/)).toBeVisible()

    // Progress-bar finns
    await expect(page.locator('.quiz-progress')).toBeVisible()

    // Klicka första svarsalternativet och svara
    const options = page.locator('.opt')
    await expect(options).not.toHaveCount(0)
    await options.first().click()

    const svaraBtn = page.getByRole('button', { name: 'Svara' })
    await expect(svaraBtn).toBeEnabled()
    await svaraBtn.click()

    // Feedback visas
    await expect(page.locator('.feedback')).toBeVisible()
    await expect(page.getByRole('button', { name: /Nästa fråga|Se resultat/ })).toBeVisible()
  })
})
