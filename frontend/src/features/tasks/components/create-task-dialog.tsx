import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"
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
import { toIsoDate } from "@/lib/format"
import { TaskPriority } from "@/types/api"
import { useCreateTask } from "../api/create-task"
import { AssigneeSelect } from "./assignee-select"
import { PrioritySelect } from "./priority-select"

const schema = z.object({
    title: z
        .string()
        .trim()
        .min(1, "Title is required.")
        .max(100, "Title must be at most 100 characters."),
    description: z
        .string()
        .max(500, "Description must be at most 500 characters."),
    priority: z.enum(["0", "1", "2"]),
    dueDate: z.string(), // "" or YYYY-MM-DD
    assignedTo: z.string().nullable(),
})

type Values = z.infer<typeof schema>

interface Props {
    open: boolean
    onOpenChange: (open: boolean) => void
    projectId: string
}

export function CreateTaskDialog({ open, onOpenChange, projectId }: Props) {
    const createTask = useCreateTask(projectId)

    const {
        register,
        control,
        handleSubmit,
        reset,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: {
            title: "",
            description: "",
            priority: String(TaskPriority.Medium) as Values["priority"],
            dueDate: "",
            assignedTo: null,
        },
    })

    function handleOpenChange(next: boolean) {
        if (!next) reset()
        onOpenChange(next)
    }

    async function onSubmit(data: Values) {
        try {
            await createTask.mutateAsync({
                title: data.title,
                description: data.description,
                priority: Number(data.priority) as TaskPriority,
                dueDate: toIsoDate(data.dueDate),
                assignedTo: data.assignedTo,
            })
            handleOpenChange(false)
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    return (
        <Dialog open={open} onOpenChange={handleOpenChange}>
            <DialogContent>
                <DialogHeader>
                    <DialogTitle>New task</DialogTitle>
                    <DialogDescription>
                        Add a task to this project.
                    </DialogDescription>
                </DialogHeader>

                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <Field data-invalid={!!errors.title}>
                            <FieldLabel htmlFor="task-title">Title</FieldLabel>
                            <Input
                                {...register("title")}
                                id="task-title"
                                placeholder="Task title"
                                autoComplete="off"
                                aria-invalid={!!errors.title}
                            />
                            <FieldError errors={[errors.title]} />
                        </Field>

                        <Field data-invalid={!!errors.description}>
                            <FieldLabel htmlFor="task-description">
                                Description
                            </FieldLabel>
                            <Input
                                {...register("description")}
                                id="task-description"
                                placeholder="Optional description"
                                autoComplete="off"
                                aria-invalid={!!errors.description}
                            />
                            <FieldError errors={[errors.description]} />
                        </Field>

                        <Field>
                            <FieldLabel htmlFor="task-priority">
                                Priority
                            </FieldLabel>
                            <Controller
                                name="priority"
                                control={control}
                                render={({ field }) => (
                                    <PrioritySelect
                                        id="task-priority"
                                        value={field.value}
                                        onChange={field.onChange}
                                    />
                                )}
                            />
                        </Field>

                        <Field>
                            <FieldLabel htmlFor="task-due">Due date</FieldLabel>
                            <Input
                                {...register("dueDate")}
                                id="task-due"
                                type="date"
                            />
                        </Field>

                        <Field>
                            <FieldLabel htmlFor="task-assignee">
                                Assignee
                            </FieldLabel>
                            <Controller
                                name="assignedTo"
                                control={control}
                                render={({ field }) => (
                                    <AssigneeSelect
                                        id="task-assignee"
                                        value={field.value}
                                        onChange={field.onChange}
                                    />
                                )}
                            />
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
                            {isSubmitting ? "Creating..." : "Create task"}
                        </Button>
                    </DialogFooter>
                </form>
            </DialogContent>
        </Dialog>
    )
}