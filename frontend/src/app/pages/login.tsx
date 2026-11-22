import LoginForm from "@/features/authentication/components/login-form"
import { useNavigate } from "react-router-dom"
import { AuthLayout } from "@/features/authentication/components/auth-layout"

export default function Login() {
    const navigate = useNavigate()
    return (
         <AuthLayout tagline="Project management for teams">
            <LoginForm onSuccess={() => navigate("/dashboard")} />
        </AuthLayout>
    )
}
