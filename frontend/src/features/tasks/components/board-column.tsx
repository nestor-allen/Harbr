import { useDroppable } from "@dnd-kit/core"
import { Badge } from "@/components/ui/badge"
import { StatusLabel, type Task, type TaskStatus } from "@/types/api"
import { DraggableTaskCard } from "./task-card"

interface Props {
    status: TaskStatus
    tasks: Task[]
    onTaskSelect: (task: Task) => void
}

export function BoardColumn({ status, tasks, onTaskSelect }: Props) {
    const { setNodeRef, isOver } = useDroppable({
        id: `column-${status}`,
        data: { status },
    })

    return (
        <section className="flex flex-col gap-3" aria-label={StatusLabel[status]}>
            <div className="flex items-center justify-between">
                <h3 className="text-sm font-semibold">{StatusLabel[status]}</h3>
                <Badge variant="secondary">{tasks.length}</Badge>
            </div>

            <div
                ref={setNodeRef}
                className={`flex min-h-40 flex-col gap-2 rounded-xl p-3 transition-colors ${
                    isOver ? "bg-secondary" : "bg-muted"
                }`}
            >
                {tasks.map((task) => (
                    <DraggableTaskCard key={task.id} task={task} onSelect={onTaskSelect} />
                ))}
                {tasks.length === 0 && (
                    <p className="py-4 text-center text-xs text-muted-foreground">
                        Drop tasks here
                    </p>
                )}
            </div>
        </section>
    )
}