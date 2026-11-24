import { useQuery } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { TenantUser } from "@/types/api"

export async function getUsers(): Promise<TenantUser[]> {
    const res = await api.get<TenantUser[]>("/api/users")
    return res.data
}

export function useUsers() {
    return useQuery({
        queryKey: queryKeys.users,
        queryFn: getUsers,
        staleTime: 5 * 60_000,
    })
}