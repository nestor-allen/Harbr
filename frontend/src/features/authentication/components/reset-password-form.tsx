import { zodResolver } from "@hookform/resolvers/zod"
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
import {
    Field,
    FieldDescription,
    FieldError,
    FieldGroup,
    FieldLabel,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { getErrorMessage } from "@/lib/errors"
import { resetPassword } from "../api/reset-password"

// Match your backend's password rules.
const schema = z
    .object({
        password: z
            .string()
            .min(8, "Password must be at least 8 characters.")
            .regex(/[A-Z]/, "Include at least one uppercase letter.")
            .regex(/[0-9]/, "Include at least one number."),
        confirmPassword: z.string(),
    })
    .refine((v) => v.password === v.confirmPassword, {
        message: "Passwords do not match.",
        path: ["confirmPassword"],
    })

type Values = z.infer<typeof schema>

interface Props {
    token: string
    onSuccess?: () => void
}

export default function ResetPasswordForm({ token, onSuccess }: Props) {
    const {
        register,
        handleSubmit,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: { password: "", confirmPassword: "" },
    })

    async function onSubmit(data: Values) {
        try {
            await resetPassword({
                token,
                newPassword: data.password,
                confirmPassword: data.confirmPassword,
            })
            onSuccess?.()
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    return (
        <Card className="w-full sm:max-w-md">
            <CardHeader>
                <CardTitle>Choose a new password</CardTitle>
                <CardDescription>
                    Enter a new password for your account.
                </CardDescription>
            </CardHeader>
            <CardContent>
                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <Field data-invalid={!!errors.password}>
                            <FieldLabel htmlFor="password">
                                New password
                            </FieldLabel>
                            <Input
                                {...register("password")}
                                id="password"
                                type="password"
                                placeholder="••••••••"
                                autoComplete="new-password"
                                aria-invalid={!!errors.password}
                            />
                            <FieldDescription>
                                At least 8 characters, with an uppercase letter
                                and a number.
                            </FieldDescription>
                            <FieldError errors={[errors.password]} />
                        </Field>

                        <Field data-invalid={!!errors.confirmPassword}>
                            <FieldLabel htmlFor="confirmPassword">
                                Confirm password
                            </FieldLabel>
                            <Input
                                {...register("confirmPassword")}
                                id="confirmPassword"
                                type="password"
                                placeholder="••••••••"
                                autoComplete="new-password"
                                aria-invalid={!!errors.confirmPassword}
                            />
                            <FieldError errors={[errors.confirmPassword]} />
                        </Field>

                        <FormError message={errors.root?.message} />

                        <Field orientation="horizontal">
                            <Button
                                type="submit"
                                className="w-full"
                                disabled={isSubmitting}
                            >
                                {isSubmitting ? "Saving..." : "Reset password"}
                            </Button>
                        </Field>
                    </FieldGroup>
                </form>
            </CardContent>
        </Card>
    )
}
