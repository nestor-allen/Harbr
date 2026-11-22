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
import { Field, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { getErrorMessage } from "@/lib/errors"
import { useCreateProject } from "../api/create-project"


const schema = z.object({
    name: z
        .string()
        .trim()
        .min(1, "Project name is required.")
        .max(100, "Project name must be at most 100 characters."),
    description: z
        .string()
        .max(500, "Description must be at most 500 characters."),
})

type Values = z.infer<typeof schema>

interface Props {
    open: boolean
    onOpenChange: (open: boolean) => void
}

export function CreateProjectDialog({ open, onOpenChange }: Props) {
    const createProject = useCreateProject()

    const {
        register,
        handleSubmit,
        reset,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: { name: "", description: "" },
    })

    function handleOpenChange(next: boolean) {
        if (!next) reset()
        onOpenChange(next)
    }

    async function onSubmit(data: Values) {
        try {
            await createProject.mutateAsync(data)
            handleOpenChange(false)
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    return (
        <Dialog open={open} onOpenChange={handleOpenChange}>
            <DialogContent>
                <DialogHeader>
                    <DialogTitle>New project</DialogTitle>
                    <DialogDescription>
                        Create a new project for your team.
                    </DialogDescription>
                </DialogHeader>

                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <Field data-invalid={!!errors.name}>
                            <FieldLabel htmlFor="project-name">Project name</FieldLabel>
                            <Input
                                {...register("name")}
                                id="project-name"
                                placeholder="e.g. Website Redesign"
                                autoComplete="off"
                                aria-invalid={!!errors.name}
                            />
                            <FieldError errors={[errors.name]} />
                        </Field>

                        <Field data-invalid={!!errors.description}>
                            <FieldLabel htmlFor="project-description">
                                Description
                            </FieldLabel>
                            <Input
                                {...register("description")}
                                id="project-description"
                                placeholder="What is this project about?"
                                autoComplete="off"
                                aria-invalid={!!errors.description}
                            />
                            <FieldError errors={[errors.description]} />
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
                            {isSubmitting ? "Creating..." : "Create project"}
                        </Button>
                    </DialogFooter>
                </form>
            </DialogContent>
        </Dialog>
    )
}