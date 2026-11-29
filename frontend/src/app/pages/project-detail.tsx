import { useState } from "react"
import { Link, Navigate, useParams } from "react-router-dom"
import { AppLayout } from "@/components/layout/app-layout"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Separator } from "@/components/ui/separator"
import { Skeleton } from "@/components/ui/skeleton"
import { isNotFound, useProject } from "@/features/projects/api/get-project"
import { ProjectNotFound } from "@/features/projects/components/project-not-found"
import { Board } from "@/features/tasks/components/board"
import { CreateTaskDialog } from "@/features/tasks/components/create-task-dialog"

function ProjectDetail({
    id,
    createOpen,
    setCreateOpen,
}: {
    id: string
    createOpen: boolean
    setCreateOpen: (open: boolean) => void
}) {
    const { data: project, isLoading, isError, error, refetch } = useProject(id)

    if (isLoading) {
        return (
            <div className="p-8" aria-busy="true">
                <Skeleton className="mb-8 h-10 w-64" />
                <div className="grid gap-6 md:grid-cols-3">
                    {[0, 1, 2].map((i) => (
                        <Skeleton key={i} className="h-64 rounded-xl" />
                    ))}
                </div>
            </div>
        )
    }

    if (isError && isNotFound(error)) {
        return (
            <div className="p-8">
                <ProjectNotFound />
            </div>
        )
    }

    if (isError || !project) {
        return (
            <div className="p-8">
                <Card className="mx-auto max-w-md">
                    <CardContent className="text-center">
                        <p className="text-sm text-muted-foreground">
                            Couldn't load this project.
                        </p>
                        <Button
                            size="sm"
                            variant="outline"
                            className="mt-4"
                            onClick={() => refetch()}
                        >
                            Try again
                        </Button>
                    </CardContent>
                </Card>
            </div>
        )
    }

    return (
        <>
            <header className="flex items-center justify-between border-b bg-white px-8 py-4">
                <div className="flex items-center gap-3">
                    <Button
                        variant="outline"
                        size="sm"
                        nativeButton={false}
                        render={<Link to="/dashboard" />}
                    >
                        Back
                    </Button>
                    <Separator orientation="vertical" className="h-11" />
                    <div>
                        <h1 className="text-lg font-semibold tracking-tight">
                            {project.name}
                        </h1>
                        {project.description && (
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
        </>
    )
}

export default function ProjectDetailPage() {
    const { id } = useParams<{ id: string }>()
    const [createOpen, setCreateOpen] = useState(false)

    if (!id) return <Navigate to="/dashboard" replace />

    return (
        <AppLayout>
            <ProjectDetail
                id={id}
                createOpen={createOpen}
                setCreateOpen={setCreateOpen}
            />
        </AppLayout>
    )
}
