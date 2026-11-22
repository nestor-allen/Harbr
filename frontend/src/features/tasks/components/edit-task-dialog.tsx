import { useMemo, useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"
import * as z from "zod"

import { FormError } from "@/components/form-error"
import {
    AlertDialog,
    AlertDialogAction,
    AlertDialogCancel,
    AlertDialogContent,
    AlertDialogDescription,
    AlertDialogFooter,
    AlertDialogHeader,
    AlertDialogTitle,
    AlertDialogTrigger,
} from "@/components/ui/alert-dialog"
import { Button } from "@/components/ui/button"
import {
    Dialog,
    DialogContent,
    DialogDescription,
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
import type { Task, TaskPriority } from "@/types/api"
import { useDeleteTask } from "../api/delete-task"
import { useUpdateTask } from "../api/update-task"
import { PrioritySelect } from "./priority-select"
import { toIsoDate } from "@/lib/format"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { useAssignTask } from "../api/assign-task"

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
    dueDate: z.string(),
})

type Values = z.infer<typeof schema>

function toFormValues(task: Task): Values {
    return {
        title: task.title,
        description: task.description ?? "",
        priority: String(task.priority) as Values["priority"],
        dueDate: task.dueDate ? task.dueDate.slice(0, 10) : "",
    }
}

interface Props {
    task: Task | null
    projectId: string
    onOpenChange: (open: boolean) => void
}

export function EditTaskDialog({ task, projectId, onOpenChange }: Props) {
    const updateTask = useUpdateTask(projectId)
    const deleteTask = useDeleteTask(projectId)
    const [deleteError, setDeleteError] = useState<string | null>(null)

    const userId = useAuthStore((s) => s.user?.userId)
    const assignTask = useAssignTask(projectId)
    const [assignError, setAssignError] = useState<string | null>(null)

    const isMine = !!task?.assignedTo && task.assignedTo === userId
    const assigneeLabel = !task?.assignedTo
        ? "Unassigned"
        : isMine
          ? "Assigned to you"
          : "Assigned to a teammate"

    // Memoized so the form only re-syncs when a different task is opened.
    const values = useMemo(
        () => (task ? toFormValues(task) : undefined),
        // eslint-disable-next-line react-hooks/exhaustive-deps
        [task?.id]
    )

    const {
        register,
        control,
        handleSubmit,
        setError,
        formState: { errors, isSubmitting },
    } = useForm<Values>({
        resolver: zodResolver(schema),
        values,
    })

    async function onSubmit(data: Values) {
        if (!task) return
        try {
            await updateTask.mutateAsync({
                taskId: task.id,
                title: data.title,
                description: data.description,
                priority: Number(data.priority) as TaskPriority,
                dueDate: toIsoDate(data.dueDate),
                assignedTo: task.assignedTo,
            })
            onOpenChange(false)
        } catch (err) {
            setError("root", { message: getErrorMessage(err) })
        }
    }

    async function handleDelete() {
        if (!task) return
        setDeleteError(null)
        try {
            await deleteTask.mutateAsync(task.id)
            onOpenChange(false)
        } catch (err) {
            setDeleteError(getErrorMessage(err))
        }
    }

    async function handleAssign(assignedTo: string | null) {
        if (!task) return
        setAssignError(null)
        try {
            await assignTask.mutateAsync({ taskId: task.id, assignedTo })
        } catch (err) {
            setAssignError(getErrorMessage(err))
        }
    }

    return (
        <Dialog open={!!task} onOpenChange={onOpenChange}>
            <DialogContent>
                <DialogHeader>
                    <DialogTitle>Edit task</DialogTitle>
                    <DialogDescription>
                        Update the details of this task.
                    </DialogDescription>
                </DialogHeader>

                <form onSubmit={handleSubmit(onSubmit)} noValidate>
                    <FieldGroup>
                        <Field data-invalid={!!errors.title}>
                            <FieldLabel htmlFor="edit-title">Title</FieldLabel>
                            <Input
                                {...register("title")}
                                id="edit-title"
                                autoComplete="off"
                                aria-invalid={!!errors.title}
                            />
                            <FieldError errors={[errors.title]} />
                        </Field>

                        <Field data-invalid={!!errors.description}>
                            <FieldLabel htmlFor="edit-description">
                                Description
                            </FieldLabel>
                            <Input
                                {...register("description")}
                                id="edit-description"
                                autoComplete="off"
                                aria-invalid={!!errors.description}
                            />
                            <FieldError errors={[errors.description]} />
                        </Field>

                        <Field>
                            <FieldLabel htmlFor="edit-priority">
                                Priority
                            </FieldLabel>
                            <Controller
                                name="priority"
                                control={control}
                                render={({ field }) => (
                                    <PrioritySelect
                                        id="edit-priority"
                                        value={field.value}
                                        onChange={field.onChange}
                                    />
                                )}
                            />
                        </Field>

                        <Field>
                            <FieldLabel htmlFor="edit-due">Due date</FieldLabel>
                            <Input
                                {...register("dueDate")}
                                id="edit-due"
                                type="date"
                            />
                        </Field>

                        <Field>
                            <FieldLabel>Assignee</FieldLabel>
                            <div className="flex items-center justify-between gap-2">
                                <span className="text-sm text-muted-foreground">
                                    {assigneeLabel}
                                </span>
                                <Button
                                    type="button"
                                    variant="outline"
                                    size="sm"
                                    disabled={assignTask.isPending || !userId}
                                    onClick={() =>
                                        handleAssign(
                                            isMine ? null : (userId ?? null)
                                        )
                                    }
                                >
                                    {isMine ? "Unassign" : "Assign to me"}
                                </Button>
                            </div>
                        </Field>

                        <FormError
                            message={
                                errors.root?.message ??
                                deleteError ??
                                assignError
                            }
                        />
                    </FieldGroup>

                    <div className="mt-6 flex items-center justify-between">
                        <AlertDialog>
                            <AlertDialogTrigger
                                render={
                                    <Button
                                        type="button"
                                        variant="destructive"
                                        size="sm"
                                    />
                                }
                            >
                                Delete
                            </AlertDialogTrigger>
                            <AlertDialogContent>
                                <AlertDialogHeader>
                                    <AlertDialogTitle>
                                        Delete this task?
                                    </AlertDialogTitle>
                                    <AlertDialogDescription>
                                        "{task?.title}" will be removed from the
                                        project.
                                    </AlertDialogDescription>
                                </AlertDialogHeader>
                                <AlertDialogFooter>
                                    <AlertDialogCancel>
                                        Cancel
                                    </AlertDialogCancel>
                                    <AlertDialogAction onClick={handleDelete}>
                                        Delete
                                    </AlertDialogAction>
                                </AlertDialogFooter>
                            </AlertDialogContent>
                        </AlertDialog>

                        <div className="flex gap-2">
                            <Button
                                type="button"
                                variant="ghost"
                                onClick={() => onOpenChange(false)}
                            >
                                Cancel
                            </Button>
                            <Button type="submit" disabled={isSubmitting}>
                                {isSubmitting ? "Saving..." : "Save"}
                            </Button>
                        </div>
                    </div>
                </form>
            </DialogContent>
        </Dialog>
    )
}
