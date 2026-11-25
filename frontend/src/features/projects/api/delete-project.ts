import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { Project } from "@/types/api"

export function useDeleteProject() {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async (projectId: Project["id"]) => {
            await api.delete(`/api/projects/${projectId}`)
        },
        onSuccess: async () => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: queryKeys.projects }),
                queryClient.invalidateQueries({ queryKey: queryKeys.myTasks }),
            ])
        },
    })
}
