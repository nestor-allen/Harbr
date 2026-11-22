import { useQuery } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { Project } from "@/types/api"


interface ProjectsResponse {
    projects: Project[]
    totalCount: number
    page: number
    pageSize: number
}

export async function getProjects(): Promise<Project[]> {
    const res = await api.get<ProjectsResponse>("/api/projects")
    return res.data.projects
}

export function useProjects() {
    return useQuery({ queryKey: queryKeys.projects, queryFn: getProjects })
}