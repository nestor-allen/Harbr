import { useDraggable } from "@dnd-kit/core"
import { Badge } from "@/components/ui/badge"
import { Card, CardContent } from "@/components/ui/card"
import { formatDate } from "@/lib/format"
import { PriorityLabel, TaskPriority, type Task } from "@/types/api"

export function TaskCardContent({ task }: { task: Task }) {
    return (
        <Card className="gap-0 py-3 shadow-sm">
            <CardContent className="px-3">
                <p className="text-sm font-medium leading-snug">{task.title}</p>
                {task.description && (
                    <p className="mt-1 line-clamp-2 text-xs text-muted-foreground">
                        {task.description}
                    </p>
                )}
                <div className="mt-3 flex items-center justify-between">
                    <Badge
                        variant={
                            task.priority === TaskPriority.High ? "destructive" : "secondary"
                        }
                    >
                        {PriorityLabel[task.priority]}
                    </Badge>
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
            className={`touch-none cursor-grab rounded-xl transition hover:[&>div]:border-primary/40 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring active:cursor-grabbing ${
                isDragging ? "opacity-40" : ""
            }`}
        >
            <TaskCardContent task={task} />
        </div>
    )
}