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
import { acceptInvite } from "../api/accept-invite"

// Mirrors the backend validator: 8+ characters, an uppercase letter, a number.
const schema = z
    .object({
        firstName: z
            .string()
            .trim()
            .min(1, "First name is required.")
            .max(50, "First name must be at most 50 characters."),
        lastName: z
            .string()
            .trim()
            .min(1, "Last name is required.")
            .max(50, "Last name must be at most 50 characters."),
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

export default function AcceptInviteForm({ token, onSuccess }: Props) {
    const {
        register,
        handleSubmit,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: {
            firstName: "",
            lastName: "",
            password: "",
            confirmPassword: "",
        },
    })

    async function onSubmit(data: Values) {
        try {
            await acceptInvite({
                token,
                firstName: data.firstName,
                lastName: data.lastName,
                password: data.password,
            })
            onSuccess?.()
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    return (
        <Card className="w-full sm:max-w-md">
            <CardHeader>
                <CardTitle>Join your team</CardTitle>
                <CardDescription>
                    Create your account to join the workspace you were invited
                    to.
                </CardDescription>
            </CardHeader>
            <CardContent>
                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <div className="grid grid-cols-2 gap-4">
                            <Field data-invalid={!!errors.firstName}>
                                <FieldLabel htmlFor="firstName">
                                    First name
                                </FieldLabel>
                                <Input
                                    {...register("firstName")}
                                    id="firstName"
                                    placeholder="Jane"
                                    autoComplete="given-name"
                                    aria-invalid={!!errors.firstName}
                                />
                                <FieldError errors={[errors.firstName]} />
                            </Field>

                            <Field data-invalid={!!errors.lastName}>
                                <FieldLabel htmlFor="lastName">
                                    Last name
                                </FieldLabel>
                                <Input
                                    {...register("lastName")}
                                    id="lastName"
                                    placeholder="Doe"
                                    autoComplete="family-name"
                                    aria-invalid={!!errors.lastName}
                                />
                                <FieldError errors={[errors.lastName]} />
                            </Field>
                        </div>

                        <Field data-invalid={!!errors.password}>
                            <FieldLabel htmlFor="password">Password</FieldLabel>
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
                                {isSubmitting
                                    ? "Creating account..."
                                    : "Create account"}
                            </Button>
                        </Field>
                    </FieldGroup>
                </form>
            </CardContent>
        </Card>
    )
}