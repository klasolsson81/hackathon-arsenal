import { test, expect } from '@playwright/test'

test.describe('Smoke', () => {
  test('startsidan laddar — sidebar, rubrik och stats-strip syns', async ({ page }) => {
    await page.goto('/')
    await page.waitForLoadState('networkidle')

    // Sidebar logo
    await expect(page.getByText('StudyBuddy')).toBeVisible()

    // Sidebar nav item active
    const minaKurserBtn = page.getByRole('button', { name: 'Mina kurser' })
    await expect(minaKurserBtn).toBeVisible()
    await expect(minaKurserBtn).toHaveClass(/active/)

    // Page heading
    await expect(page.getByRole('heading', { name: 'Mina kurser' })).toBeVisible()

    // Stats strip — 4 stat-kort
    const statsSection = page.locator('[aria-label="Statistik"]')
    await expect(statsSection).toBeVisible()
    const statCards = statsSection.locator('.stat')
    await expect(statCards).toHaveCount(4)

    // Varje stat har en label och ett värde
    await expect(statsSection.getByText('Aktiva kurser')).toBeVisible()
    await expect(statsSection.getByText('Frågor i banken')).toBeVisible()
    await expect(statsSection.getByText('Snittbehärskning')).toBeVisible()
    await expect(statsSection.getByText('Redo för tentan')).toBeVisible()

    // Minst en kurs syns (seedad)
    await expect(page.getByText('ASP.NET Core Web API')).toBeVisible()
  })
})
