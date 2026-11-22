import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { Task, TaskStatus } from "@/types/api"

export function useUpdateTaskStatus(projectId: string) {
    const queryClient = useQueryClient()
    const key = queryKeys.tasks(projectId)

    return useMutation({
        mutationFn: async (vars: { taskId: string; status: TaskStatus }) => {
            await api.patch(`/api/tasks/${vars.taskId}/status`, {
                status: vars.status,
            })
        },

        onMutate: async ({ taskId, status }) => {
            await queryClient.cancelQueries({ queryKey: key })
            const previous = queryClient.getQueryData<Task[]>(key)
            queryClient.setQueryData<Task[]>(key, (old) =>
                old?.map((t) => (t.id === taskId ? { ...t, status } : t))
            )
            return { previous }
        },
        onError: (_err, _vars, context) => {
            if (context?.previous) queryClient.setQueryData(key, context.previous)
        },
        onSettled: () => {
            queryClient.invalidateQueries({ queryKey: key })
            queryClient.invalidateQueries({ queryKey: queryKeys.projects })
            queryClient.invalidateQueries({ queryKey: queryKeys.myTasks })
        },
    })
}