import { useState } from "react"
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
import { getErrorMessage } from "@/lib/errors"
import type { Project } from "@/types/api"
import { useDeleteProject } from "../api/delete-project"

interface Props {
    project: Project | null
    onOpenChange: (open: boolean) => void
}

export function DeleteProjectDialog({ project, onOpenChange }: Props) {
    const deleteProject = useDeleteProject()
    const [error, setError] = useState<string | null>(null)

    function handleOpenChange(next: boolean) {
        if (!next) setError(null)
        onOpenChange(next)
    }

    async function handleDelete() {
        if (!project) return
        setError(null)

        try {
            await deleteProject.mutateAsync(project.id)
            handleOpenChange(false)
        } catch (err) {
            setError(getErrorMessage(err))
        }
    }

    return (
        <Dialog open={!!project} onOpenChange={handleOpenChange}>
            <DialogContent>
                <DialogHeader>
                    <DialogTitle>Delete project</DialogTitle>
                    <DialogDescription>
                        Are you sure you want to delete{" "}
                        <span className="font-medium text-foreground">
                            {project?.name}
                        </span>
                        ? This action cannot be undone.
                    </DialogDescription>
                </DialogHeader>

                <FormError message={error ?? undefined} />

                <DialogFooter className="mt-6">
                    <Button
                        type="button"
                        variant="ghost"
                        onClick={() => handleOpenChange(false)}
                    >
                        Cancel
                    </Button>
                    <Button
                        type="button"
                        variant="destructive"
                        disabled={deleteProject.isPending}
                        onClick={handleDelete}
                    >
                        {deleteProject.isPending ? "Deleting..." : "Delete project"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    )
}
