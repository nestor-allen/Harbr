import type { Project } from "@/types/api"
import * as z from "zod"
import { useUpdateProject } from "../api/update-project"
import { zodResolver } from "@hookform/resolvers/zod"
import { useForm } from "react-hook-form"
import { getErrorMessage } from "@/lib/errors"
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog"
import { useMemo } from "react"
import {
    Field,
    FieldError,
    FieldGroup,
    FieldLabel,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { FormError } from "@/components/form-error"
import { Button } from "@/components/ui/button"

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

function toFormValues(project: Project): Values {
    return {
        name: project.name,
        description: project.description ?? "",
    }
}

interface Props {
    project: Project | null
    onOpenChange: (open: boolean) => void
}

export function UpdateProjectDialog({ project, onOpenChange }: Props) {
    const updateProject = useUpdateProject()

    const values = useMemo(
        () => (project ? toFormValues(project) : undefined),
        [project]
    )

    const {
        register,
        handleSubmit,
        reset,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        values,
    })

    function handleOpenChange(next: boolean) {
        if (!next) reset(values)
        onOpenChange(next)
    }

    async function onSubmit(data: Values) {
        if (!project) return
        try {
            await updateProject.mutateAsync({
                projectId: project.id,
                name: data.name,
                description: data.description,
            })
            handleOpenChange(false)
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    return (
        <Dialog open={!!project} onOpenChange={handleOpenChange}>
            <DialogContent>
                <DialogHeader>
                    <DialogTitle>Edit project</DialogTitle>
                    <DialogDescription>
                        Update the details of this project.
                    </DialogDescription>
                </DialogHeader>

                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <Field data-invalid={!!errors.name}>
                            <FieldLabel htmlFor="project-name">
                                Project name
                            </FieldLabel>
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
                            onClick={() => onOpenChange(false)}
                        >
                            Cancel
                        </Button>
                        <Button type="submit" disabled={isSubmitting}>
                            {isSubmitting ? "Saving..." : "Save changes"}
                        </Button>
                    </DialogFooter>
                </form>
            </DialogContent>
        </Dialog>
    )
}
