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

const formSchema = z.object({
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
        .min(1, "First name is required.")
        .max(50, "First name must not exceed 50 characters."),
    lastName: z
        .string()
        .min(1, "Last name is required.")
        .max(50, "Last name must not exceed 50 characters."),
    adminEmail: z.email("Enter a valid email address."),
    adminPassword: z.string().min(8, "Password must be at least 8 characters."),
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

        },
    })

    // Register once so we can wrap its onChange for the slug auto-fill.
    const companyName = register("companyName")

    async function onSubmit(data: SignUpValues) {
        try {
            await signUp(data)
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
                const title = err.response?.data?.title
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
                                <FieldError errors={[errors.adminPassword]} />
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