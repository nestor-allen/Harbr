import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { TaskPriority } from "@/types/api"

export interface CreateTaskInput {
    title: string
    description: string
    priority: TaskPriority
    dueDate: string | null
    assignedTo: string | null
}

export function useCreateTask(projectId: string) {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async (input: CreateTaskInput) => {
            await api.post(`/api/projects/${projectId}/tasks`, {
                ...input
            })
        },
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: queryKeys.tasks(projectId) })
            queryClient.invalidateQueries({ queryKey: queryKeys.projects })
            queryClient.invalidateQueries({ queryKey: queryKeys.myTasks })
        },
    })
}