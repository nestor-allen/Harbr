import { zodResolver } from "@hookform/resolvers/zod"
import { useForm } from "react-hook-form"
import * as z from "zod"

import { FormError } from "@/components/form-error"
import { Button } from "@/components/ui/button"
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog"
import {
    Field,
    FieldError,
    FieldGroup,
    FieldLabel,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { getErrorMessage } from "@/lib/errors"
import { useInviteUser } from "../api/invite-user"

const schema = z.object({
    email: z.email("Enter a valid email address."),
})

type Values = z.infer<typeof schema>

interface Props {
    open: boolean
    onOpenChange: (open: boolean) => void
}

export function InviteMemberDialog({ open, onOpenChange }: Props) {
    const invite = useInviteUser()

    const {
        register,
        handleSubmit,
        reset,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: { email: "" },
    })

    function handleOpenChange(next: boolean) {
        if (!next) reset()
        onOpenChange(next)
    }

    async function onSubmit(data: Values) {
        try {
            await invite.mutateAsync(data)
            handleOpenChange(false)
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    return (
        <Dialog open={open} onOpenChange={handleOpenChange}>
            <DialogContent>
                <DialogHeader>
                    <DialogTitle>Invite a teammate</DialogTitle>
                    <DialogDescription>
                        We'll email them a link to join your workspace. It
                        expires in 48 hours.
                    </DialogDescription>
                </DialogHeader>

                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <Field data-invalid={!!errors.email}>
                            <FieldLabel htmlFor="invite-email">
                                Email
                            </FieldLabel>
                            <Input
                                {...register("email")}
                                id="invite-email"
                                type="email"
                                placeholder="teammate@company.com"
                                autoComplete="off"
                                aria-invalid={!!errors.email}
                            />
                            <FieldError errors={[errors.email]} />
                        </Field>

                        <FormError message={errors.root?.message} />
                    </FieldGroup>

                    <DialogFooter className="mt-6">
                        <Button
                            type="button"
                            variant="ghost"
                            onClick={() => handleOpenChange(false)}
                        >
                            Cancel
                        </Button>
                        <Button type="submit" disabled={isSubmitting}>
                            {isSubmitting ? "Sending..." : "Send invite"}
                        </Button>
                    </DialogFooter>
                </form>
            </DialogContent>
        </Dialog>
    )
}