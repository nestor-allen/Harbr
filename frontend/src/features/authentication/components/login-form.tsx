import { Button } from "@/components/ui/button"
import axios from "axios"
import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
} from "@/components/ui/card"
import {
    Field,
    FieldDescription,
    FieldGroup,
    FieldLabel,
    FieldSet,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { useAuthStore } from "../store/auth-store"
import { useState } from "react"
import { login } from "../api/login"

export default function LoginForm({ onSuccess }: { onSuccess?: () => void }) {
    const setAuth = useAuthStore((s) => s.setAuth)

    const [email, setEmail] = useState("")
    const [password, setPassword] = useState("")
    const [error, setError] = useState("")
    const [loading, setLoading] = useState(false)

    async function handleSubmit(e: React.FormEvent) {
        e.preventDefault()
        setError("")
        setLoading(true)

        try {
            const { token, userId, tenantId, role } = await login({
                email,
                password,
            })
            setAuth(token, { userId, email, tenantId, role })
            onSuccess?.()
        } catch (err) {
            if (axios.isAxiosError(err) && err.response?.status === 401) {
                setError("Invalid email or password.")
            } else {
                setError("Something went wrong. Please try again.")
            }
        } finally {
            setLoading(false)
        }
    }

    return (
        <Card className="w-full sm:max-w-md">
            <CardHeader>
                <CardTitle>Sign In</CardTitle>
                <CardDescription>
                    Enter your email and password to access your workspace.
                </CardDescription>
            </CardHeader>
            <CardContent>
                <form onSubmit={handleSubmit}>
                    <FieldSet className="w-fill max-w-sm">
                        <FieldGroup>
                            <Field>
                                <FieldLabel htmlFor="email">Email</FieldLabel>
                                <FieldDescription>
                                    Enter in your email.
                                </FieldDescription>
                                <Input
                                    id="email"
                                    type="email"
                                    autoComplete="email"
                                    placeholder="you@company.com"
                                    value={email}
                                    onChange={(e) => setEmail(e.target.value)}
                                    required
                                />
                            </Field>
                            <Field>
                                <FieldLabel htmlFor="password">
                                    Password
                                </FieldLabel>
                                <FieldDescription>
                                    Enter in your password.
                                </FieldDescription>
                                <Input
                                    id="password"
                                    type="password"
                                    autoComplete="current-password"
                                    placeholder="••••••••"
                                    value={password}
                                    onChange={(e) =>
                                        setPassword(e.target.value)
                                    }
                                    required
                                />
                            </Field>
                        </FieldGroup>
                        <FieldGroup>
                            {error && (
                                <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-600">
                                    {error}
                                </p>
                            )}
                            <Field orientation="horizontal">
                                <Button type="submit" disabled={loading}>
                                    {loading ? "Signing in..." : "Submit"}
                                </Button>
                            </Field>
                        </FieldGroup>
                    </FieldSet>
                </form>
            </CardContent>
        </Card>
    )
}
