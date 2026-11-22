import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"

export function useDeleteTask(projectId: string) {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async (taskId: string) => {
            await api.delete(`/api/projects/${projectId}/tasks/${taskId}`)
        },
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: queryKeys.tasks(projectId) })
            queryClient.invalidateQueries({ queryKey: queryKeys.projects }) // task counts
            queryClient.invalidateQueries({ queryKey: queryKeys.myTasks })
        },
    })
}