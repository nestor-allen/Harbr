import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { TaskPriority, TaskStatus } from "@/types/api"

export interface UpdateTaskInput {
    taskId: string
    title: string
    description: string
    priority: TaskPriority
    status: TaskStatus
    dueDate: string | null
}

export function useUpdateTask(projectId: string) {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async ({ taskId, ...body }: UpdateTaskInput) => {
            await api.put(`/api/projects/${projectId}/tasks/${taskId}`, body)
        },
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: queryKeys.tasks(projectId) })
            queryClient.invalidateQueries({ queryKey: queryKeys.myTasks })
        },
    })
}