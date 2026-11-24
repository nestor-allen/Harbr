import { useDraggable } from "@dnd-kit/core"
import { Badge } from "@/components/ui/badge"
import { Card, CardContent } from "@/components/ui/card"
import { formatDate, shortName } from "@/lib/format"
import { PriorityLabel, TaskPriority, type Task } from "@/types/api"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { useUsers } from "../api/get-users"

export function TaskCardContent({ task }: { task: Task }) {
    const userId = useAuthStore((s) => s.user?.userId)
    const { data: users } = useUsers()

    const isMine = !!task.assignedTo && task.assignedTo === userId
    const assignee = users?.find((u) => u.userId === task.assignedTo)
    const assigneeName = isMine
        ? "You"
        : assignee
            ? shortName(assignee)
            :undefined

    return (
        <Card className="gap-0 py-3 shadow-sm">
            <CardContent className="px-3">
                <p className="text-sm leading-snug font-medium">{task.title}</p>
                {task.description && (
                    <p className="mt-1 line-clamp-2 text-xs text-muted-foreground">
                        {task.description}
                    </p>
                )}
                <div className="mt-3 flex items-center justify-between">
                    <div className="flex items-center gap-1.5">
                        <Badge
                            variant={
                                task.priority === TaskPriority.High
                                    ? "destructive"
                                    : "secondary"
                            }
                        >
                            {PriorityLabel[task.priority]}
                        </Badge>
                        {assigneeName && <Badge variant="outline">{assigneeName}</Badge>}
                    </div>
                    {task.dueDate && (
                        <span className="text-xs text-muted-foreground">
                            {formatDate(task.dueDate)}
                        </span>
                    )}
                </div>
            </CardContent>
        </Card>
    )
}

interface DraggableTaskCardProps {
    task: Task
    onSelect: (task: Task) => void
}

export function DraggableTaskCard({ task, onSelect }: DraggableTaskCardProps) {
    const { attributes, listeners, setNodeRef, isDragging } = useDraggable({
        id: task.id,
    })

    return (
        <div
            ref={setNodeRef}
            {...attributes}
            {...listeners}

            onClick={() => onSelect(task)}

            onKeyDown={(e) => {
                listeners?.onKeyDown?.(e)
                if (e.key === "Enter") onSelect(task)
            }}
            className={`cursor-grab touch-none rounded-xl transition focus-visible:ring-2 focus-visible:ring-ring focus-visible:outline-none active:cursor-grabbing hover:[&>div]:border-primary/40 ${
                isDragging ? "opacity-40" : ""
            }`}
        >
            <TaskCardContent task={task} />
        </div>
    )
}
