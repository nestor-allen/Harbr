import { useState } from "react"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import type { Project } from "@/types"
import { useProjects } from "../api/get-projects"
import { CreateProjectDialog } from "./create-project-dialog"
import { DeleteProjectDialog } from "./delete-project-dialog"
import { ProjectCard } from "./project-card"
import { UpdateProjectDialog } from "./update-project-dialog"

export function ProjectList() {
    const {
        data,
        isLoading,
        isError,
        refetch,
        fetchNextPage,
        hasNextPage,
        isFetchingNextPage,
    } = useProjects()
    const role = useAuthStore((s) => s.user?.role)
    const [createOpen, setCreateOpen] = useState(false)
    const [projectToEdit, setProjectToEdit] = useState<Project | null>(null)
    const [projectToDelete, setProjectToDelete] = useState<Project | null>(null)

    const canManageProjects = role !== "Member"
    const projects = data?.projects

    return (
        <section
            className="flex flex-col gap-4"
            aria-labelledby="projects-heading"
        >
            <div className="flex items-center justify-between">
                <h3 id="projects-heading" className="text-base font-semibold">
                    Projects
                </h3>
                {canManageProjects && (
                    <Button size="sm" onClick={() => setCreateOpen(true)}>
                        + New project
                    </Button>
                )}
            </div>

            {isLoading && (
                <div className="flex flex-col gap-3" aria-busy="true">
                    {[0, 1, 2].map((i) => (
                        <Skeleton key={i} className="h-36 rounded-xl" />
                    ))}
                </div>
            )}

            {isError && (
                <Card>
                    <CardContent className="text-center">
                        <p className="text-sm text-muted-foreground">
                            Couldn't load your projects.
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
            )}

            {projects && projects.length === 0 && (
                <Card>
                    <CardContent className="py-4 text-center">
                        <p className="text-sm text-muted-foreground">
                            No projects yet.
                            {!canManageProjects &&
                                " Ask an admin to create one."}
                        </p>
                        {canManageProjects && (
                            <Button
                                size="sm"
                                className="mt-4"
                                onClick={() => setCreateOpen(true)}
                            >
                                Create your first project
                            </Button>
                        )}
                    </CardContent>
                </Card>
            )}

            {projects && projects.length > 0 && (
                <>
                    <ul className="flex flex-col gap-3">
                        {projects.map((project) => (
                            <li key={project.id}>
                                <ProjectCard
                                    project={project}
                                    onEdit={
                                        canManageProjects
                                            ? setProjectToEdit
                                            : undefined
                                    }
                                    onDelete={
                                        canManageProjects
                                            ? setProjectToDelete
                                            : undefined
                                    }
                                />
                            </li>
                        ))}
                    </ul>

                    <div className="flex flex-col items-center gap-2">
                        <p className="text-xs text-muted-foreground">
                            Showing {projects.length} of {data.totalCount}
                        </p>
                        {hasNextPage && (
                            <Button
                                variant="outline"
                                size="sm"
                                disabled={isFetchingNextPage}
                                onClick={() => fetchNextPage()}
                            >
                                {isFetchingNextPage
                                    ? "Loading..."
                                    : "Load more"}
                            </Button>
                        )}
                    </div>
                </>
            )}

            {canManageProjects && (
                <>
                    <CreateProjectDialog
                        open={createOpen}
                        onOpenChange={setCreateOpen}
                    />
                    <UpdateProjectDialog
                        project={projectToEdit}
                        onOpenChange={(open) => {
                            if (!open) setProjectToEdit(null)
                        }}
                    />
                    <DeleteProjectDialog
                        project={projectToDelete}
                        onOpenChange={(open) => {
                            if (!open) setProjectToDelete(null)
                        }}
                    />
                </>
            )}
        </section>
    )
}