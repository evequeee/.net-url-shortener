import { Routes, Route } from 'react-router-dom'
import Layout from './components/Layout'
import LoginPage from './pages/LoginPage'
import UrlsTablePage from './pages/UrlsTablePage'
import UrlInfoPage from './pages/UrlInfoPage'
import AboutPage from './pages/AboutPage'
import ProtectedRoute from './components/ProtectedRoute'

function App() {
  return (
    <Routes>
      <Route path="/" element={<Layout />}>
        <Route index element={<UrlsTablePage />} />
        <Route path="login" element={<LoginPage />} />
        <Route path="urls/:id" element={
          <ProtectedRoute>
            <UrlInfoPage />
          </ProtectedRoute>
        } />
        <Route path="about" element={<AboutPage />} />
      </Route>
    </Routes>
  )
}

export default App
