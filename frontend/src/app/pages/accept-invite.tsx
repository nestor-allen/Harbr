import { Link, useNavigate, useSearchParams } from "react-router-dom"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import AcceptInviteForm from "@/features/authentication/components/accept-invite-form"
import { AuthLayout } from "@/features/authentication/components/auth-layout"

export default function AcceptInvitePage() {
    const navigate = useNavigate()
    const [params] = useSearchParams()
    const token = params.get("token")

    return (
        <AuthLayout tagline="You've been invited to a workspace">
            {token ? (
                <AcceptInviteForm
                    token={token}
                    onSuccess={() => navigate("/login")}
                />
            ) : (
                <Card>
                    <CardContent className="text-center">
                        <p className="text-sm text-muted-foreground">
                            This invite link is missing its token. Ask your
                            admin to send a new invite.
                        </p>
                        <Button
                            variant="outline"
                            size="sm"
                            className="mt-4"
                            nativeButton={false}
                            render={<Link to="/login" />}
                        >
                            Go to sign in
                        </Button>
                    </CardContent>
                </Card>
            )}
        </AuthLayout>
    )
}