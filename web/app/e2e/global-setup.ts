async function globalSetup() {
  const res = await fetch('http://localhost:5095/api/demo/reset', { method: 'POST' })
  if (!res.ok) throw new Error(`Demo reset failed: ${res.status}`)
  console.log('  ✓ Demo reset — DB clean and seeded')
}

export default globalSetup
