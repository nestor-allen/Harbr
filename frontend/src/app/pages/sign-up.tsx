import { AuthLayout } from "@/features/authentication/components/auth-layout";
import SignUpForm from "@/features/authentication/components/sign-up-form";
import { useNavigate } from "react-router-dom";




export default function SignUp() {
    const navigate = useNavigate()
    return (
        <AuthLayout tagline="Set up your team workspace">
            <SignUpForm onSuccess={() => navigate("/login")} />
        </AuthLayout>
    )
}
