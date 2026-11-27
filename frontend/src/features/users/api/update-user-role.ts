import { useMutation, useQueryClient } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import { UserRole, type RoleName } from "@/types/index"

export interface UpdateUserRoleInput {
    userId: string
    role: RoleName
}

export function useUpdateUserRole() {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: async ({ userId, role }: UpdateUserRoleInput) => {
            await api.patch(`/api/users/${userId}/role`, { role: UserRole[role] })
        },
        onSuccess: () =>
            queryClient.invalidateQueries({ queryKey: queryKeys.users }),
    })
}