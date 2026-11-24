import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"

export interface AssignTaskInput {
    taskId: string
    assignedTo: string | null
}

export function useAssignTask(projectId: string) {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async ({ taskId, assignedTo }: AssignTaskInput) => {
            await api.patch(`/api/tasks/${taskId}/assign`, { assignedTo })
        },
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: queryKeys.tasks(projectId) })
            queryClient.invalidateQueries({ queryKey: queryKeys.myTasks })
        },
    })
}