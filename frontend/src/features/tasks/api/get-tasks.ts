import { useQuery } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { Task } from "@/types/api"

// Confirm in the Network tab which shape your API returns, then delete the other branch.
type TasksResponse = Task[] | { tasks: Task[] }

export async function getTasks(projectId: string): Promise<Task[]> {
    const res = await api.get<TasksResponse>(`/api/projects/${projectId}/tasks`)
    return Array.isArray(res.data) ? res.data : res.data.tasks
}

export function useTasks(projectId: string) {
    return useQuery({
        queryKey: queryKeys.tasks(projectId),
        queryFn: () => getTasks(projectId),
    })
}