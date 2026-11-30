import { zodResolver } from "@hookform/resolvers/zod"
import { useState } from "react"
import { Link } from "react-router-dom"
import { useForm } from "react-hook-form"
import * as z from "zod"

import { FormError } from "@/components/form-error"
import { Button } from "@/components/ui/button"
import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
} from "@/components/ui/card"
import { Field, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { getErrorMessage } from "@/lib/errors"
import { forgotPassword } from "../api/forgot-password"

const schema = z.object({
    email: z.email("Enter a valid email address."),
})

type Values = z.infer<typeof schema>

export default function ForgotPasswordForm() {
    const [sentTo, setSentTo] = useState<string | null>(null)

    const {
        register,
        handleSubmit,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: { email: "" },
    })

    async function onSubmit(data: Values) {
        try {
            await forgotPassword(data)
            setSentTo(data.email)
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    if (sentTo) {
        return (
            <Card className="w-full sm:max-w-md">
                <CardHeader>
                    <CardTitle>Check your email</CardTitle>
                    <CardDescription>
                        If an account exists for {sentTo}, we've sent a link to
                        reset your password. It expires soon.
                    </CardDescription>
                </CardHeader>
                <CardContent>
                    <Button
                        variant="outline"
                        className="w-full"
                        nativeButton={false}
                        render={<Link to="/login" />}
                    >
                        Back to sign in
                    </Button>
                </CardContent>
            </Card>
        )
    }

    return (
        <Card className="w-full sm:max-w-md">
            <CardHeader>
                <CardTitle>Forgot your password?</CardTitle>
                <CardDescription>
                    Enter your email and we'll send you a reset link.
                </CardDescription>
            </CardHeader>
            <CardContent>
                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <Field data-invalid={!!errors.email}>
                            <FieldLabel htmlFor="email">Email</FieldLabel>
                            <Input
                                {...register("email")}
                                id="email"
                                type="email"
                                autoComplete="email"
                                placeholder="janedoe@company.com"
                                aria-invalid={!!errors.email}
                            />
                            <FieldError errors={[errors.email]} />
                        </Field>

                        <FormError message={errors.root?.message} />

                        <Field orientation="horizontal">
                            <Button type="submit" className="w-full" disabled={isSubmitting}>
                                {isSubmitting ? "Sending..." : "Send reset link"}
                            </Button>
                        </Field>

                        <p className="text-center text-sm text-muted-foreground">
                            Remembered it?{" "}
                            <Button
                                variant="link"
                                className="h-auto p-0"
                                nativeButton={false}
                                render={<Link to="/login" />}
                            >
                                Sign in
                            </Button>
                        </p>
                    </FieldGroup>
                </form>
            </CardContent>
        </Card>
    )
}