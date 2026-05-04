import { test, expect } from '@playwright/test'

test.describe('Navigation', () => {
  test('sidebar-navigation — aktiv state följer med på varje sida', async ({ page }) => {
    await page.goto('/')
    await page.waitForLoadState('networkidle')

    await expect(page.getByRole('button', { name: 'Mina kurser' })).toHaveClass(/active/)
    await expect(page.getByRole('button', { name: 'Resultat' })).not.toHaveClass(/active/)

    await page.getByRole('button', { name: 'Resultat' }).click()
    await page.waitForLoadState('networkidle')
    await expect(page).toHaveURL('/results')
    await expect(page.getByRole('heading', { name: 'Resultat' })).toBeVisible()
    await expect(page.getByRole('button', { name: 'Resultat' })).toHaveClass(/active/)
    await expect(page.getByRole('button', { name: 'Mina kurser' })).not.toHaveClass(/active/)

    await page.getByRole('button', { name: 'Inställningar' }).click()
    await page.waitForLoadState('networkidle')
    await expect(page).toHaveURL('/settings')
    await expect(page.getByRole('button', { name: 'Inställningar' })).toHaveClass(/active/)

    await page.getByRole('button', { name: 'Mina kurser' }).click()
    await page.waitForLoadState('networkidle')
    await expect(page).toHaveURL('/')
    await expect(page.getByRole('heading', { name: 'Mina kurser' })).toBeVisible()
    await expect(page.getByRole('button', { name: 'Mina kurser' })).toHaveClass(/active/)
  })

  test('kontextuell sidebar-sektion visas när man är inne på en kurs', async ({ page }) => {
    const coursesRes = await page.request.get('http://localhost:5095/api/courses')
    const courses = await coursesRes.json() as Array<{ id: string; name: string }>
    const seeded = courses.find(c => c.name === 'ASP.NET Core Web API')
    expect(seeded).toBeDefined()

    // Inte på kurs-route — ingen kontextuell sektion
    await page.goto('/')
    await page.waitForLoadState('networkidle')
    await expect(page.locator('.sidebar__context')).not.toBeVisible()

    // Gå till kursdashboarden
    await page.goto(`/courses/${seeded!.id}`)
    await page.waitForLoadState('networkidle')

    // Kontextuell sektion visas
    await expect(page.locator('.sidebar__context')).toBeVisible()
    await expect(page.getByRole('button', { name: 'Översikt' })).toBeVisible()
    await expect(page.getByRole('button', { name: /Material/ })).toBeVisible()
    await expect(page.getByRole('button', { name: /Områden/ })).toBeVisible()
    await expect(page.getByRole('button', { name: /Quiz/ })).toBeVisible()

    // Sub-nav navigerar korrekt
    await page.getByRole('button', { name: /Material/ }).click()
    await expect(page).toHaveURL(new RegExp(`/courses/${seeded!.id}/material`))
    await expect(page.locator('.sidebar__context')).toBeVisible()
  })
})
