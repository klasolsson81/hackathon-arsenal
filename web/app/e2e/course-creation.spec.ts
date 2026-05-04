import { test, expect } from '@playwright/test'

test.describe('Kurs-skapande', () => {
  test('skapar en ny kurs och den syns i listan — stats uppdateras', async ({ page }) => {
    await page.goto('/')
    await page.waitForLoadState('networkidle')

    // Räkna kurser innan
    const statCards = page.locator('[aria-label="Statistik"] .stat')
    const beforeText = await statCards.nth(0).locator('.stat__value').textContent()
    const coursesBefore = parseInt(beforeText ?? '0', 10)

    // Klicka Ny kurs
    await page.getByRole('button', { name: 'Ny kurs' }).click()

    // Formulär visas — skriv kursnamn
    const input = page.getByPlaceholder(/Kursnamn/)
    await expect(input).toBeVisible()
    await input.fill('Test Course E2E')

    // Klicka Skapa
    await page.getByRole('button', { name: 'Skapa' }).click()

    // Navigeras till CourseInputPage
    await expect(page).toHaveURL(/\/courses\//)

    // Gå tillbaka till kurslistan
    await page.goto('/')
    await page.waitForLoadState('networkidle')

    // Ny kurs syns i listan
    await expect(page.getByText('Test Course E2E')).toBeVisible()

    // Aktiva kurser ökade
    const afterText = await page.locator('[aria-label="Statistik"] .stat').nth(0).locator('.stat__value').textContent()
    const coursesAfter = parseInt(afterText ?? '0', 10)
    expect(coursesAfter).toBeGreaterThan(coursesBefore)
  })
})
