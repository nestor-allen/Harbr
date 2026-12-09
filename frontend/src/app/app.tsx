import { lazy, Suspense } from "react"
import { ErrorBoundary } from "react-error-boundary"
import { Navigate, Route, Routes } from "react-router-dom"
import { Button } from "@/components/ui/button"
import ProtectedRoute from "@/features/authentication/components/protected-route"

const LandingPage = lazy(() => import("@/app/pages/landing"))
const LoginPage = lazy(() => import("@/app/pages/login"))
const RegisterPage = lazy(() => import("@/app/pages/sign-up"))
const DashboardPage = lazy(() => import("@/app/pages/dashboard"))
const ProjectDetailPage = lazy(() => import("@/app/pages/project-detail"))
const TeamPage = lazy(() => import("@/app/pages/team"))
const AcceptInvitePage = lazy(() => import("@/app/pages/accept-invite"))
const ForgotPasswordPage = lazy(() => import("@/app/pages/forgot-password"))
const ResetPasswordPage = lazy(() => import("@/app/pages/reset-password"))

function ErrorFallback({ resetErrorBoundary }: { resetErrorBoundary: () => void }) {
    return (
        <div role="alert" className="flex min-h-screen flex-col items-center justify-center gap-4">
            <p className="text-sm text-muted-foreground">Something went wrong.</p>
            <Button onClick={resetErrorBoundary}>Try again</Button>
        </div>
    )
}

export default function App() {
    return (
        <ErrorBoundary FallbackComponent={ErrorFallback}>
            <Suspense fallback={<div className="p-8 text-sm text-muted-foreground">Loading...</div>}>
                <Routes>
                    <Route path="/" element={<LandingPage />} />
                    <Route path="/login" element={<LoginPage />} />
                    <Route path="/register" element={<RegisterPage />} />
                    <Route path="/accept-invite" element={<AcceptInvitePage />} />
                    <Route path="/forgot-password" element={<ForgotPasswordPage />} />
                    <Route path="/reset-password" element={<ResetPasswordPage />} />

                    <Route element={<ProtectedRoute />}>
                        <Route path="/dashboard" element={<DashboardPage />} />
                        <Route path="/projects/:id" element={<ProjectDetailPage />} />
                        <Route path="/team" element={<TeamPage />} />
                    </Route>

                    <Route path="*" element={<Navigate to="/dashboard" replace />} />
                </Routes>
            </Suspense>
        </ErrorBoundary>
    )
}