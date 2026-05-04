import { test, expect } from '@playwright/test'

test.describe('Kurs-skapande', () => {
  test('skapar kurs, lägger till material, genererar quiz och startar det', async ({ page }) => {
    await page.goto('/')
    await page.waitForLoadState('networkidle')

    // Räkna kurser innan
    const statCards = page.locator('[aria-label="Statistik"] .stat')
    const beforeText = await statCards.nth(0).locator('.stat__value').textContent()
    const coursesBefore = parseInt(beforeText ?? '0', 10)

    // Klicka Ny kurs
    await page.getByRole('button', { name: 'Ny kurs' }).click()
    const input = page.getByPlaceholder(/Kursnamn/)
    await expect(input).toBeVisible()
    await input.fill('Test Course E2E')
    await page.getByRole('button', { name: 'Skapa' }).click()

    // Navigeras till CourseDashboardPage
    await expect(page).toHaveURL(/\/courses\/[^/]+$/)
    await page.waitForLoadState('networkidle')

    // Dashboard ska visa kursnamnet
    await expect(page.getByText('Test Course E2E')).toBeVisible()

    // Klicka Material-kortet
    await page.getByRole('link', { name: /Material/ }).first().click()
    await expect(page).toHaveURL(/\/courses\/[^/]+\/material/)

    // Byt till Text-fliken
    await page.getByRole('tab', { name: 'Text' }).click()

    const sampleText = [
      'React är ett JavaScript-bibliotek för att bygga användargränssnitt.',
      'Det använder en komponentbaserad arkitektur och virtual DOM för effektiv rendering.',
      'Hooks som useState och useEffect ger funktionella komponenter tillgång till state och sidoeffekter.',
      'TanStack Query hanterar server-state med caching, bakgrunds-refetch och optimistiska uppdateringar.',
      'TypeScript lägger till statisk typning ovanpå JavaScript och fångar fel redan vid kompilering.',
    ].join(' ')
    await page.locator('textarea').fill(sampleText)

    // Lägg till material (<2 sek utan AI)
    await page.getByRole('button', { name: 'Lägg till material' }).click()
    await expect(page.getByText('Material tillagt i kursen')).toBeVisible({ timeout: 10000 })

    // Gå till quiz-sidan
    await page.getByRole('link', { name: /Gå till quiz/ }).click()
    await expect(page).toHaveURL(/\/courses\/[^/]+\/quiz/)

    // Generera quiz (AI tar 15-20 sek)
    await page.getByRole('button', { name: /Skapa nytt quiz/ }).click()
    await expect(page.getByText(/AI genererar frågor/)).toBeVisible({ timeout: 5000 })
    await expect(page).toHaveURL(/\/attempts\//, { timeout: 60000 })

    // Quiz-sidan renderas
    await expect(page.getByText(/Fråga 1 av \d+/)).toBeVisible({ timeout: 10000 })

    // Verifiera att kursen syns i listan
    await page.goto('/')
    await page.waitForLoadState('networkidle')
    await expect(page.getByText('Test Course E2E')).toBeVisible()

    const afterText = await page.locator('[aria-label="Statistik"] .stat').nth(0).locator('.stat__value').textContent()
    const coursesAfter = parseInt(afterText ?? '0', 10)
    expect(coursesAfter).toBeGreaterThan(coursesBefore)
  })
})
