import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"

export interface InviteUserInput {
    email: string
}

export function useInviteUser() {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async (input: InviteUserInput) => {
            const res = await api.post("/api/users/invite", input)
            return res.data
        },
        onSuccess: () =>
            queryClient.invalidateQueries({ queryKey: queryKeys.users }),
    })
}