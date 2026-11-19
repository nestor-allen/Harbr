import LoginForm from "@/features/authentication/components/login-form"
import { useNavigate } from "react-router-dom"

export default function Login() {
    const navigate = useNavigate()
    return (
        <div className="flex min-h-screen w-full items-center justify-center">
            <LoginForm onSuccess={() => navigate('/dashboard')}/>
        </div>
    )
}
