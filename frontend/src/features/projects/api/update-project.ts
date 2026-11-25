import api from "@/lib/axios";
import { queryKeys } from "@/lib/query-keys";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import type { UpdateProjectInput } from "../types";

export function useUpdateProject() {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async ({projectId, ...body }: UpdateProjectInput) => {
            await api.put(`/api/projects/${projectId}`, body)
        },
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: queryKeys.projects })
        }
    })
}