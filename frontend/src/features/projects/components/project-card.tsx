import { Pencil, Trash2 } from "lucide-react"
import { Link } from "react-router-dom"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
} from "@/components/ui/card"
import { Progress } from "@/components/ui/progress"
import type { Project } from "@/types"

interface Props {
    project: Project
    onEdit?: (project: Project) => void
    onDelete?: (project: Project) => void
}

export function ProjectCard({ project, onEdit, onDelete }: Props) {
    const { taskCount, doneCount } = project
    const percent = taskCount > 0 ? Math.round((doneCount / taskCount) * 100) : 0

    return (
        <Link
            to={`/projects/${project.id}`}
            className="block rounded-xl focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
        >
            <Card className="transition hover:border-primary/40 hover:shadow-sm">
                <CardHeader>
                    <div className="flex items-start justify-between gap-4">
                        <div className="min-w-0 flex-1">
                            <CardTitle className="truncate">{project.name}</CardTitle>
                            <CardDescription className="mt-1 truncate">
                                {project.description || "No description"}
                            </CardDescription>
                        </div>

                        <div className="flex shrink-0 items-center gap-1">
                            <span className="mr-1 text-sm">
                                <span className="font-semibold">{taskCount}</span>
                                <span className="text-muted-foreground"> tasks</span>
                            </span>

                            {onEdit && (
                                <Button
                                    type="button"
                                    variant="ghost"
                                    size="icon"
                                    className="h-8 w-8 text-muted-foreground hover:text-foreground"
                                    aria-label={`Edit ${project.name}`}
                                    onClick={(e) => {
                                        e.preventDefault()
                                        e.stopPropagation()
                                        onEdit(project)
                                    }}
                                >
                                    <Pencil className="h-4 w-4" />
                                </Button>
                            )}

                            {onDelete && (
                                <Button
                                    type="button"
                                    variant="ghost"
                                    size="icon"
                                    className="h-8 w-8 text-muted-foreground hover:text-destructive"
                                    aria-label={`Delete ${project.name}`}
                                    onClick={(e) => {
                                        e.preventDefault()
                                        e.stopPropagation()
                                        onDelete(project)
                                    }}
                                >
                                    <Trash2 className="h-4 w-4" />
                                </Button>
                            )}
                        </div>
                    </div>
                </CardHeader>

                <CardContent className="flex flex-col gap-3">
                    <div>
                        <div className="mb-1.5 flex justify-between text-xs text-muted-foreground">
                            <span>
                                {doneCount} of {taskCount} done
                            </span>
                            <span>{percent}%</span>
                        </div>
                        <Progress value={percent} className="h-1.5" />
                    </div>

                    <div className="flex gap-2">
                        <Badge variant="secondary">{project.todoCount} todo</Badge>
                        <Badge variant="secondary">{project.inProgressCount} in progress</Badge>
                        <Badge variant="secondary">{project.doneCount} done</Badge>
                    </div>
                </CardContent>
            </Card>
        </Link>
    )
}