import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'

export default createVuetify({
  components,
  directives,
  theme: {
    defaultTheme: 'dark',
    themes: {
      dark: {
        dark: true,
        colors: {
          primary: '#7C4DFF',
          secondary: '#FF6D00',
          accent: '#00BFA5',
          error: '#FF5252',
          warning: '#FFC107',
          info: '#2196F3',
          success: '#4CAF50',
          background: '#121212',
          surface: '#1E1E1E',
        }
      },
      light: {
        dark: false,
        colors: {
          primary: '#6200EA',
          secondary: '#FF6D00',
          accent: '#00BFA5',
          error: '#FF5252',
          warning: '#FFC107',
          info: '#2196F3',
          success: '#4CAF50',
          background: '#F5F3EF',
          surface: '#FFFFFF',
          'surface-variant': '#EDE9E3',
          'on-background': '#2C2C2C',
          'on-surface': '#2C2C2C',
        }
      }
    }
  }
})
