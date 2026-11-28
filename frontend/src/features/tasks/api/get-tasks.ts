import { useQuery } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { Task } from "@/types"


const PAGE_SIZE = 100
const MAX_PAGES = 50

type TasksResponse =
    | Task[]
    | { tasks: Task[]; totalCount?: number; page?: number; pageSize?: number }


export async function getTasks(projectId: string): Promise<Task[]> {
    const all: Task[] = []

    for (let page = 1; page <= MAX_PAGES; page++) {
        const res = await api.get<TasksResponse>(
            `/api/projects/${projectId}/tasks`,
            { params: { page, pageSize: PAGE_SIZE } }
        )

        if (Array.isArray(res.data)) return res.data

        const { tasks, totalCount = 0 } = res.data
        all.push(...tasks)

        if (tasks.length === 0 || all.length >= totalCount) break
    }

    return all
}

export function useTasks(projectId: string) {
    return useQuery({
        queryKey: queryKeys.tasks(projectId),
        queryFn: () => getTasks(projectId),
    })
}