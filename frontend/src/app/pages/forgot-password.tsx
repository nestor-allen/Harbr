import { AuthLayout } from "@/features/authentication/components/auth-layout"
import ForgotPasswordForm from "@/features/authentication/components/forgot-password-form"

export default function ForgotPassword() {
    return (
        <AuthLayout tagline="Reset your password">
            <ForgotPasswordForm />
        </AuthLayout>
    )
}