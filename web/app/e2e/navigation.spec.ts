import { test, expect } from '@playwright/test'

test.describe('Navigation', () => {
  test('sidebar-navigation — aktiv state följer med på varje sida', async ({ page }) => {
    await page.goto('/')
    await page.waitForLoadState('networkidle')

    // Startsida: "Mina kurser" är aktiv
    await expect(page.getByRole('button', { name: 'Mina kurser' })).toHaveClass(/active/)
    await expect(page.getByRole('button', { name: 'Resultat' })).not.toHaveClass(/active/)

    // Klicka "Resultat"
    await page.getByRole('button', { name: 'Resultat' }).click()
    await page.waitForLoadState('networkidle')
    await expect(page).toHaveURL('/results')
    await expect(page.getByRole('heading', { name: 'Resultat' })).toBeVisible()
    await expect(page.getByRole('button', { name: 'Resultat' })).toHaveClass(/active/)
    await expect(page.getByRole('button', { name: 'Mina kurser' })).not.toHaveClass(/active/)

    // Klicka "Inställningar"
    await page.getByRole('button', { name: 'Inställningar' }).click()
    await page.waitForLoadState('networkidle')
    await expect(page).toHaveURL('/settings')
    await expect(page.getByRole('button', { name: 'Inställningar' })).toHaveClass(/active/)

    // Klicka "Mina kurser" — tillbaka till /
    await page.getByRole('button', { name: 'Mina kurser' }).click()
    await page.waitForLoadState('networkidle')
    await expect(page).toHaveURL('/')
    await expect(page.getByRole('heading', { name: 'Mina kurser' })).toBeVisible()
    await expect(page.getByRole('button', { name: 'Mina kurser' })).toHaveClass(/active/)
  })
})
