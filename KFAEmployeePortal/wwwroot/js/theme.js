(() => {
  const root = document.documentElement
  const storedTheme = localStorage.getItem('kfa_theme')
  const storedAccent = localStorage.getItem('kfa_accent')
  const storedSurface = localStorage.getItem('kfa_surface')

  const setAccent = (accent) => {
    root.classList.remove('accent-blue', 'accent-green', 'accent-purple', 'accent-red')
    if (accent) root.classList.add(accent)
  }

  const setSurface = (surface) => {
    root.classList.remove('theme-smokewhite')
    if (surface === 'smokewhite') root.classList.add('theme-smokewhite')
  }

  const setTheme = (theme) => {
    if (theme === 'dark') root.classList.add('dark')
    else root.classList.remove('dark')
  }

  setTheme(storedTheme || 'light')
  setAccent(storedAccent || 'accent-blue')
  setSurface(storedSurface || 'default')

  window.kfaTheme = {
    toggleTheme: () => {
      const isDark = root.classList.contains('dark')
      const next = isDark ? 'light' : 'dark'
      localStorage.setItem('kfa_theme', next)
      setTheme(next)
      return next
    },
    setAccent: (accent) => {
      localStorage.setItem('kfa_accent', accent)
      setAccent(accent)
    },
    setSurface: (surface) => {
      localStorage.setItem('kfa_surface', surface)
      setSurface(surface)
    },
    getTheme: () => (root.classList.contains('dark') ? 'dark' : 'light'),
    getAccent: () => {
      const match = ['accent-blue', 'accent-green', 'accent-purple', 'accent-red'].find((c) => root.classList.contains(c))
      return match || 'accent-blue'
    },
    getSurface: () => (root.classList.contains('theme-smokewhite') ? 'smokewhite' : 'default')
  }

  const bindUi = () => {
    const headerToggle = document.getElementById('kfa-theme-toggle')
    if (headerToggle) {
      headerToggle.addEventListener('click', () => window.kfaTheme.toggleTheme())
    }

    const settingsToggle = document.getElementById('kfa-theme-toggle-settings')
    if (settingsToggle) {
      settingsToggle.addEventListener('click', () => window.kfaTheme.toggleTheme())
    }

    const loginToggle = document.getElementById('kfa-theme-toggle-login')
    if (loginToggle) {
      loginToggle.addEventListener('click', () => window.kfaTheme.toggleTheme())
    }

    const accentButtons = document.querySelectorAll('[data-kfa-accent]')
    accentButtons.forEach((btn) => {
      btn.addEventListener('click', () => {
        const accent = btn.getAttribute('data-kfa-accent')
        if (accent) window.kfaTheme.setAccent(accent)
      })
    })

    const surfaceButtons = document.querySelectorAll('[data-kfa-surface]')
    surfaceButtons.forEach((btn) => {
      btn.addEventListener('click', () => {
        const surface = btn.getAttribute('data-kfa-surface')
        if (surface) window.kfaTheme.setSurface(surface)
      })
    })
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', bindUi)
  } else {
    bindUi()
  }
})()

