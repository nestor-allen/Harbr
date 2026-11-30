import { Link, useNavigate, useSearchParams } from "react-router-dom"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { AuthLayout } from "@/features/authentication/components/auth-layout"
import ResetPasswordForm from "@/features/authentication/components/reset-password-form"

export default function ResetPassword() {
    const navigate = useNavigate()
    const [params] = useSearchParams()
    const token = params.get("token")

    return (
        <AuthLayout tagline="Reset your password">
            {token ? (
                <ResetPasswordForm token={token} onSuccess={() => navigate("/login")} />
            ) : (
                <Card>
                    <CardContent className="text-center">
                        <p className="text-sm text-muted-foreground">
                            This reset link is missing its token. Request a new one.
                        </p>
                        <Button
                            variant="outline"
                            size="sm"
                            className="mt-4"
                            nativeButton={false}
                            render={<Link to="/forgot-password" />}
                        >
                            Request a new link
                        </Button>
                    </CardContent>
                </Card>
            )}
        </AuthLayout>
    )
}