import { useQuery } from "@tanstack/react-query"
import axios from "axios"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { Project } from "@/types/index"

export async function getProject(id: string): Promise<Project> {
    const res = await api.get<Project>(`/api/projects/${id}`)
    return res.data
}

export function isNotFound(err: unknown) {
    return axios.isAxiosError(err) && err.response?.status === 404
}

export function useProject(id: string) {
    return useQuery({
        queryKey: queryKeys.project(id),
        queryFn: () => getProject(id),
        retry: (count, err) => !isNotFound(err) && count < 1,
    })
}