(() => {
  const root = document.documentElement
  const storedTheme = localStorage.getItem('kfa_theme')
  const storedAccent = localStorage.getItem('kfa_accent')

  const setAccent = (accent) => {
    root.classList.remove('accent-blue', 'accent-green', 'accent-purple', 'accent-red')
    if (accent) root.classList.add(accent)
  }

  const setTheme = (theme) => {
    if (theme === 'dark') root.classList.add('dark')
    else root.classList.remove('dark')
  }

  setTheme(storedTheme || 'light')
  setAccent(storedAccent || 'accent-blue')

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
    getTheme: () => (root.classList.contains('dark') ? 'dark' : 'light'),
    getAccent: () => {
      const match = ['accent-blue', 'accent-green', 'accent-purple', 'accent-red'].find((c) => root.classList.contains(c))
      return match || 'accent-blue'
    }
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
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', bindUi)
  } else {
    bindUi()
  }
})()

