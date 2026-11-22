import { useState } from "react"
import {
    DndContext,
    DragOverlay,
    KeyboardSensor,
    PointerSensor,
    pointerWithin,
    useSensor,
    useSensors,
} from "@dnd-kit/core"
import type { DragEndEvent, DragStartEvent } from "@dnd-kit/core"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { TaskStatus, type Task } from "@/types/api"
import { useTasks } from "../api/get-tasks"
import { useUpdateTaskStatus } from "../api/update-task-status"
import { BoardColumn } from "./board-column"
import { EditTaskDialog } from "./edit-task-dialog"
import { TaskCardContent } from "./task-card"

const COLUMNS = [TaskStatus.Todo, TaskStatus.InProgress, TaskStatus.Done]

export function Board({ projectId }: { projectId: string }) {
    const { data: tasks = [], isLoading, isError, refetch } = useTasks(projectId)
    const updateStatus = useUpdateTaskStatus(projectId)
    const [activeTask, setActiveTask] = useState<Task | null>(null)

    // Store the id, not the object, so the dialog always sees fresh data
    // and closes by itself if the task is deleted.
    const [editingId, setEditingId] = useState<string | null>(null)
    const editingTask = tasks.find((t) => t.id === editingId) ?? null

    const sensors = useSensors(
        useSensor(PointerSensor, { activationConstraint: { distance: 5 } }),
        // Space only, so Enter stays free for "open task".
        useSensor(KeyboardSensor, {
            keyboardCodes: { start: ["Space"], cancel: ["Escape"], end: ["Space"] },
        })
    )

    function handleDragStart(event: DragStartEvent) {
        setActiveTask(tasks.find((t) => t.id === event.active.id) ?? null)
    }

    function handleDragEnd(event: DragEndEvent) {
        setActiveTask(null)
        const { active, over } = event

        const task = tasks.find((t) => t.id === active.id)
        const nextStatus = over?.data.current?.status as TaskStatus | undefined

        if (!task || nextStatus === undefined || nextStatus === task.status) return
        updateStatus.mutate({ taskId: task.id, status: nextStatus })
    }

    if (isLoading) {
        return (
            <div className="grid gap-6 md:grid-cols-3" aria-busy="true">
                {COLUMNS.map((c) => (
                    <Skeleton key={c} className="h-64 rounded-xl" />
                ))}
            </div>
        )
    }

    if (isError) {
        return (
            <Card>
                <CardContent className="text-center">
                    <p className="text-sm text-muted-foreground">Couldn't load tasks.</p>
                    <Button size="sm" variant="outline" className="mt-4" onClick={() => refetch()}>
                        Try again
                    </Button>
                </CardContent>
            </Card>
        )
    }

    return (
        <>
            <DndContext
                sensors={sensors}
                collisionDetection={pointerWithin}
                onDragStart={handleDragStart}
                onDragEnd={handleDragEnd}
                onDragCancel={() => setActiveTask(null)}
            >
                <div className="grid gap-6 md:grid-cols-3">
                    {COLUMNS.map((status) => (
                        <BoardColumn
                            key={status}
                            status={status}
                            tasks={tasks.filter((t) => t.status === status)}
                            onTaskSelect={(t) => setEditingId(t.id)}
                        />
                    ))}
                </div>

                <DragOverlay>
                    {activeTask ? (
                        <div className="shadow-xl">
                            <TaskCardContent task={activeTask} />
                        </div>
                    ) : null}
                </DragOverlay>
            </DndContext>

            <EditTaskDialog
                task={editingTask}
                projectId={projectId}
                onOpenChange={(open) => {
                    if (!open) setEditingId(null)
                }}
            />
        </>
    )
}