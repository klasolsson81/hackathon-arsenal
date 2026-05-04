import { test, expect } from '@playwright/test'

test.describe('Områden', () => {
  test('dashboard: klick på concept-card navigerar till ConceptDetailPage', async ({ page }) => {
    const coursesRes = await page.request.get('http://localhost:5095/api/courses')
    const courses = await coursesRes.json() as Array<{ id: string; name: string }>
    const seeded = courses.find(c => c.name === 'ASP.NET Core Web API')
    expect(seeded).toBeDefined()

    await page.goto(`/courses/${seeded!.id}`)
    await page.waitForLoadState('networkidle')

    await expect(page.locator('.concepts-grid')).toBeVisible({ timeout: 10000 })

    const cards = page.locator('.concept-card')
    const count = await cards.count()

    if (count > 0) {
      await cards.first().click()
      await expect(page).toHaveURL(/\/courses\/.+\/areas\/.+/, { timeout: 10000 })
      await expect(page.locator('h1.page-head__title')).toBeVisible({ timeout: 8000 })
    } else {
      await expect(page.getByText(/Inga områden/)).toBeVisible()
    }
  })

  test('AreasPage: klick på area-rad navigerar till ConceptDetailPage med rätt rubrik', async ({ page }) => {
    const coursesRes = await page.request.get('http://localhost:5095/api/courses')
    const courses = await coursesRes.json() as Array<{ id: string; name: string }>
    const seeded = courses.find(c => c.name === 'ASP.NET Core Web API')
    expect(seeded).toBeDefined()

    await page.goto(`/courses/${seeded!.id}/areas`)
    await page.waitForLoadState('networkidle')

    await expect(page.getByRole('heading', { name: 'Områden' })).toBeVisible()

    const rows = page.locator('.area-row')
    const rowCount = await rows.count()

    if (rowCount > 0) {
      const firstName = await rows.first().locator('.area-row__name').textContent()
      await rows.first().click()
      await expect(page).toHaveURL(/\/courses\/.+\/areas\/.+/, { timeout: 10000 })
      await expect(page.locator('h1.page-head__title')).toHaveText(firstName ?? '', { timeout: 8000 })
    } else {
      await expect(page.getByText(/Inga områden/)).toBeVisible()
    }
  })

  test('ConceptDetailPage: Starta övning-knapp navigerar till /attempts/', async ({ page }) => {
    const coursesRes = await page.request.get('http://localhost:5095/api/courses')
    const courses = await coursesRes.json() as Array<{ id: string; name: string }>
    const seeded = courses.find(c => c.name === 'ASP.NET Core Web API')
    expect(seeded).toBeDefined()

    await page.goto(`/courses/${seeded!.id}/areas`)
    await page.waitForLoadState('networkidle')

    const rows = page.locator('.area-row')
    const rowCount = await rows.count()

    if (rowCount === 0) {
      test.skip()
      return
    }

    await rows.first().click()
    await expect(page).toHaveURL(/\/courses\/.+\/areas\/.+/, { timeout: 10000 })

    const practiceBtn = page.getByRole('button', { name: /Starta övning/ })
    await expect(practiceBtn).toBeVisible({ timeout: 8000 })
    await practiceBtn.click()

    await expect(page).toHaveURL(/\/attempts\//, { timeout: 20000 })
    await expect(page.getByText(/Fråga 1 av \d+/)).toBeVisible({ timeout: 10000 })
  })
})
