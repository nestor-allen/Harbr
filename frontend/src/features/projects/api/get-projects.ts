import { useInfiniteQuery} from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { Project } from "@/types"
import type { ProjectsResponse } from "../types"

const PAGE_SIZE = 10

export async function getProjects(): Promise<Project[]> {
    const res = await api.get<ProjectsResponse>("/api/projects")
    return res.data.projects
}

export async function getProjectsPage(page: number): Promise<ProjectsResponse> {
    const res = await api.get<ProjectsResponse>("/api/projects", {
        params: { page, pageSize: PAGE_SIZE },
    })
    return res.data
}

export function useProjects() {
    return useInfiniteQuery({
        queryKey: queryKeys.projects,
        queryFn: ({ pageParam }) => getProjectsPage(pageParam),
        initialPageParam: 1,
        getNextPageParam: (last) =>
            last.page * last.pageSize < last.totalCount ? last.page + 1 : undefined,
        select: (data) => ({
            projects: data.pages.flatMap((p) => p.projects),
            totalCount: data.pages[0]?.totalCount ?? 0,
        }),
    })
}