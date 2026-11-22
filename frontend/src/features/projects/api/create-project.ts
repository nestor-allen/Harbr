import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"

export interface CreateProjectInput {
    name: string
    description: string
}

export function useCreateProject() {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async (input: CreateProjectInput) => {
            await api.post("/api/projects", input)
        },
        onSuccess: () =>
            queryClient.invalidateQueries({ queryKey: queryKeys.projects }),
    })
}