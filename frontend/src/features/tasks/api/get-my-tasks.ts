import { useQuery } from "@tanstack/react-query"
import api from "@/lib/axios"
import { queryKeys } from "@/lib/query-keys"
import type { MyTask } from "@/types/api"

type MyTasksResponse = MyTask[] | { tasks: MyTask[] }

export async function getMyTasks(): Promise<MyTask[]> {
    const res = await api.get<MyTasksResponse>("/api/tasks/mine")
    return Array.isArray(res.data) ? res.data : res.data.tasks
}

export function useMyTasks() {
    return useQuery({ queryKey: queryKeys.myTasks, queryFn: getMyTasks })
}