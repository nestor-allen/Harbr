import { useState } from "react"
import { Navigate, useNavigate, useParams } from "react-router-dom"
import { AppLayout } from "@/components/layout/app-layout"
import { Button } from "@/components/ui/button"
import { Separator } from "@/components/ui/separator"
import { useProjects } from "@/features/projects/api/get-projects"
import { Board } from "@/features/tasks/components/board"
import { CreateTaskDialog } from "@/features/tasks/components/create-task-dialog"

export default function ProjectDetail() {
    const navigate = useNavigate()
    const { id } = useParams<{ id: string }>()
    const [createOpen, setCreateOpen] = useState(false)
    const { data: projects } = useProjects()

    if (!id) return <Navigate to="/dashboard" replace />

    const project = projects?.find((p) => p.id === id)

    return (
        <AppLayout>
            <header className="flex items-center justify-between border-b bg-white px-8 py-4">
                <div className="flex items-center gap-3">
                    <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => navigate("/dashboard")}
                    >
                        Back
                    </Button>

                    <Separator orientation="vertical" className="h-6" />
                    <div>
                        <h1 className="text-lg font-semibold tracking-tight">
                            {project?.name ?? "Project board"}
                        </h1>
                        {project?.description && (
                            <p className="text-sm text-muted-foreground">
                                {project.description}
                            </p>
                        )}
                    </div>
                </div>
                <Button size="sm" onClick={() => setCreateOpen(true)}>
                    + New task
                </Button>
            </header>

            <div className="p-8">
                <Board projectId={id} />
            </div>

            <CreateTaskDialog
                open={createOpen}
                onOpenChange={setCreateOpen}
                projectId={id}
            />
        </AppLayout>
    )
}
