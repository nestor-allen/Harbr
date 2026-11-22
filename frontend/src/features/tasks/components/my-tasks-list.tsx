import { Link } from "react-router-dom"
import { Badge } from "@/components/ui/badge"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { formatDate } from "@/lib/format"
import { cn } from "@/lib/utils"
import { PriorityLabel, StatusLabel, TaskPriority } from "@/types/api"
import { useMyTasks } from "../api/get-my-tasks"


export function MyTasksList() {
    const { data: tasks, isLoading, isError } = useMyTasks()

    return (
        <section className="flex flex-col gap-4" aria-labelledby="my-tasks-heading">
            <h3 id="my-tasks-heading" className="text-base font-semibold">
                My tasks
            </h3>

            {isLoading && (
                <div className="flex flex-col gap-2" aria-busy="true">
                    {[0, 1, 2].map((i) => (
                        <Skeleton key={i} className="h-20 rounded-xl" />
                    ))}
                </div>
            )}

            {isError && (
                <Card>
                    <CardContent className="text-center">
                        <p className="text-sm text-muted-foreground">
                            Couldn't load your tasks.
                        </p>
                    </CardContent>
                </Card>
            )}

            {tasks && tasks.length === 0 && (
                <Card>
                    <CardContent className="text-center">
                        <p className="text-sm text-muted-foreground">
                            No tasks assigned to you.
                        </p>
                    </CardContent>
                </Card>
            )}

            {tasks && tasks.length > 0 && (
                <ul className="flex flex-col gap-2">
                    {tasks.map((task) => (
                        <li key={task.id}>
                            <Link
                                to={`/projects/${task.projectId}`}
                                className="block rounded-xl focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring"
                            >
                                <Card
                                    className={cn(
                                        "gap-0 py-4 transition hover:shadow-sm",
                                        task.isOverdue && "border-destructive/30 bg-destructive/5"
                                    )}
                                >
                                    <CardContent className="px-4">
                                        <div className="flex items-start justify-between gap-2">
                                            <p
                                                className={cn(
                                                    "text-sm font-medium leading-snug",
                                                    task.isOverdue && "text-destructive"
                                                )}
                                            >
                                                {task.title}
                                            </p>
                                            <Badge
                                                variant={
                                                    task.priority === TaskPriority.High
                                                        ? "destructive"
                                                        : "secondary"
                                                }
                                                className="shrink-0"
                                            >
                                                {PriorityLabel[task.priority]}
                                            </Badge>
                                        </div>
                                        <div className="mt-2 flex items-center justify-between text-xs text-muted-foreground">
                                            <span>{StatusLabel[task.status]}</span>
                                            {task.dueDate && (
                                                <span
                                                    className={cn(
                                                        task.isOverdue &&
                                                            "font-medium text-destructive"
                                                    )}
                                                >
                                                    {task.isOverdue ? "Overdue · " : ""}
                                                    {formatDate(task.dueDate)}
                                                </span>
                                            )}
                                        </div>
                                    </CardContent>
                                </Card>
                            </Link>
                        </li>
                    ))}
                </ul>
            )}
        </section>
    )
}