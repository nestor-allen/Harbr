import { Link } from "react-router-dom"
import { Badge } from "@/components/ui/badge"
import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
} from "@/components/ui/card"
import { Progress } from "@/components/ui/progress"
import type { Project } from "@/types/api"

export function ProjectCard({ project }: { project: Project }) {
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
                        <span className="shrink-0 text-sm">
                            <span className="font-semibold">{taskCount}</span>
                            <span className="text-muted-foreground"> tasks</span>
                        </span>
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