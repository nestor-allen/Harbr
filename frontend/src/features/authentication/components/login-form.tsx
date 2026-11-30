import { Button } from "@/components/ui/button"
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
    FieldError,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import z from "zod"
import { useForm } from "react-hook-form"
import { zodResolver } from "@hookform/resolvers/zod"
import { login } from "../api/login"
import axios from "axios"
import { useAuthStore } from "../store/auth-store"
import { Link } from "react-router-dom"

const formSchema = z.object({
    email: z.email("Enter your email address."),
    password: z.string().min(1, "Enter your password."),
})

type loginValues = z.infer<typeof formSchema>

export default function LoginForm({ onSuccess }: { onSuccess?: () => void }) {
    const setAuth = useAuthStore((s) => s.setAuth)

    const {
        register,
        handleSubmit,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<loginValues>({
        resolver: zodResolver(formSchema),
        defaultValues: {
            email: "",
            password: "",
        },
    })

        async function onSubmit(data: loginValues) {
        try {
            const {
                token,
                userId,
                tenantId,
                email,
                role,
                firstName,
                lastName,
                fullName,
            } = await login(data)

            setAuth(token, {
                userId,
                email,
                tenantId,
                role,
                firstName,
                lastName,
                fullName,
            })
            onSuccess?.()
        } catch (err) {
            if (axios.isAxiosError(err)) {
                const title = err.response?.data?.title
                if (typeof title === "string") {
                    setError("root", { message: title })
                    return
                }
            }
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
                <form onSubmit={handleSubmit(onSubmit)}>
                    <FieldSet className="w-fill max-w-sm">
                        <FieldGroup>
                            <Field>
                                <FieldLabel htmlFor="email">Email</FieldLabel>
                                <FieldDescription>
                                    Enter in your email.
                                </FieldDescription>
                                <Input
                                    {...register("email")}
                                    id="email"
                                    type="email"
                                    autoComplete="email"
                                    placeholder="janedoe@company.com"
                                />
                                <FieldError errors={[errors.email]} />
                            </Field>
                            <Field>
                                <FieldLabel htmlFor="password">
                                    Password
                                </FieldLabel>
                                <FieldDescription>
                                    Enter in your password.
                                </FieldDescription>
                                <Input
                                    {...register("password")}
                                    id="password"
                                    type="password"
                                    autoComplete="current-password"
                                    placeholder="••••••••"
                                />
                                <FieldError errors={[errors.password]} />
                            </Field>
                            <div className="flex justify-end">
                                <Button
                                    variant="link"
                                    size="sm"
                                    className="h-auto p-0"
                                    nativeButton={false}
                                    render={<Link to="/forgot-password" />}
                                >
                                    Forgot password?
                                </Button>
                            </div>
                        </FieldGroup>
                        <FieldGroup>
                            {errors.root && (
                                <p className="rounded-md bg-red-50 px-3 py-2 text-sm text-red-600">
                                    {errors.root.message}
                                </p>
                            )}
                            <Field orientation="horizontal">
                                <Button type="submit" disabled={isSubmitting}>
                                    {isSubmitting ? "Signing in..." : "Submit"}
                                </Button>
                            </Field>
                        </FieldGroup>
                    </FieldSet>
                </form>
            </CardContent>
        </Card>
    )
}
