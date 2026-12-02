import { zodResolver } from "@hookform/resolvers/zod"
import axios from "axios"
import { Link } from "react-router-dom"
import { useForm } from "react-hook-form"
import * as z from "zod"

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
    FieldSet,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { signUp } from "../api/sign-up"
import { FormError } from "@/components/form-error"

const formSchema = z
    .object({
        companyName: z
            .string()
            .min(2, "Company name must be at least 2 characters."),
        subdomain: z
            .string()
            .min(2, "Subdomain must be at least 2 characters.")
            .regex(
                /^[a-z0-9]+(-[a-z0-9]+)*$/,
                "Use lowercase letters, numbers, and single hyphens only."
            ),
        firstName: z
            .string()
            .trim()
            .min(1, "First name is required.")
            .max(50, "First name must not exceed 50 characters."),
        lastName: z
            .string()
            .trim()
            .min(1, "Last name is required.")
            .max(50, "Last name must not exceed 50 characters."),
        adminEmail: z.email("Enter a valid email address."),
        adminPassword: z
            .string()
            .min(8, "Password must be at least 8 characters.")
            .regex(/[A-Z]/, "Include at least one uppercase letter.")
            .regex(/[0-9]/, "Include at least one number."),
        confirmPassword: z.string(),
    })
    .refine((v) => v.adminPassword === v.confirmPassword, {
        message: "Passwords do not match.",
        path: ["confirmPassword"],
    })

type SignUpValues = z.infer<typeof formSchema>

function slugify(value: string) {
    return value
        .toLowerCase()
        .replace(/[^a-z0-9]/g, "-")
        .replace(/-+/g, "-")
        .replace(/^-|-$/g, "")
}

export default function SignUpForm({ onSuccess }: { onSuccess?: () => void }) {
    const {
        register,
        handleSubmit,
        setValue,
        setError,
        formState: { errors, isSubmitting, dirtyFields },
    } = useForm<SignUpValues>({
        resolver: zodResolver(formSchema),
        defaultValues: {
            companyName: "",
            subdomain: "",
            firstName: "",
            lastName: "",
            adminEmail: "",
            adminPassword: "",
            confirmPassword: "",
        },
    })

    // Register once so we can wrap its onChange for the slug auto-fill.
    const companyName = register("companyName")

    async function onSubmit(data: SignUpValues) {
        try {
            await signUp({
                companyName: data.companyName,
                subdomain: data.subdomain,
                firstName: data.firstName,
                lastName: data.lastName,
                adminEmail: data.adminEmail,
                adminPassword: data.adminPassword,
            })
            onSuccess?.()
        } catch (err) {
            if (axios.isAxiosError(err)) {
                if (err.response?.status === 409) {
                    setError("subdomain", {
                        message:
                            "That subdomain is already taken. Try a different company name.",
                    })
                    return
                }
                const detail = err.response?.data?.detail
                const title = err.response?.data?.title
                if (typeof detail === "string") {
                    setError("root", { message: detail })
                    return
                }
                if (typeof title === "string") {
                    setError("root", { message: title })
                    return
                }
            }
            setError("root", {
                message: "Something went wrong. Please try again.",
            })
        }
    }

    return (
        <Card className="w-full max-w-sm">
            <CardHeader>
                <CardTitle>Create your workspace</CardTitle>
                <CardDescription>
                    Enter your company details to get started. You'll be the
                    admin.
                </CardDescription>
            </CardHeader>
            <CardContent>
                <form
                    id="form-signup"
                    onSubmit={handleSubmit(onSubmit)}
                    noValidate
                >
                    <FieldSet className="w-full max-w-sm">
                        <FieldGroup>
                            <Field data-invalid={!!errors.companyName}>
                                <FieldLabel htmlFor="companyName">
                                    Company name
                                </FieldLabel>
                                <Input
                                    {...companyName}
                                    id="companyName"
                                    placeholder="Acme Corp"
                                    autoComplete="organization"
                                    aria-invalid={!!errors.companyName}
                                    onChange={(e) => {
                                        companyName.onChange(e)
                                        if (!dirtyFields.subdomain) {
                                            setValue(
                                                "subdomain",
                                                slugify(e.target.value),
                                                { shouldValidate: true }
                                            )
                                        }
                                    }}
                                />
                                <FieldError errors={[errors.companyName]} />
                            </Field>

                            <Field data-invalid={!!errors.subdomain}>
                                <FieldLabel htmlFor="subdomain">
                                    Subdomain
                                </FieldLabel>
                                <Input
                                    {...register("subdomain")}
                                    id="subdomain"
                                    placeholder="acme-corp"
                                    autoComplete="off"
                                    aria-invalid={!!errors.subdomain}
                                />
                                <FieldDescription>
                                    Auto-generated from company name. You can
                                    edit it.
                                </FieldDescription>
                                <FieldError errors={[errors.subdomain]} />
                            </Field>

                            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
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

                            <Field data-invalid={!!errors.adminEmail}>
                                <FieldLabel htmlFor="adminEmail">
                                    Work email
                                </FieldLabel>
                                <Input
                                    {...register("adminEmail")}
                                    id="adminEmail"
                                    type="email"
                                    placeholder="janedoe@acme.com"
                                    autoComplete="email"
                                    aria-invalid={!!errors.adminEmail}
                                />
                                <FieldError errors={[errors.adminEmail]} />
                            </Field>

                            <Field data-invalid={!!errors.adminPassword}>
                                <FieldLabel htmlFor="adminPassword">
                                    Password
                                </FieldLabel>
                                <Input
                                    {...register("adminPassword")}
                                    id="adminPassword"
                                    type="password"
                                    placeholder="••••••••"
                                    autoComplete="new-password"
                                    aria-invalid={!!errors.adminPassword}
                                />
                                <FieldDescription>
                                    At least 8 characters, with an uppercase
                                    letter and number.
                                </FieldDescription>
                                <FieldError errors={[errors.adminPassword]} />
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
                        </FieldGroup>

                        <FieldGroup>
                            <FormError message={errors.root?.message} />
                            <Field orientation="horizontal">
                                <Button
                                    type="submit"
                                    className="w-full"
                                    disabled={isSubmitting}
                                >
                                    {isSubmitting
                                        ? "Creating workspace..."
                                        : "Create workspace"}
                                </Button>
                            </Field>
                            <p className="text-center text-sm text-muted-foreground">
                                Already have an account?{" "}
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
                    </FieldSet>
                </form>
            </CardContent>
        </Card>
    )
}