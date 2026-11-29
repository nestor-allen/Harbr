export const queryKeys = {
    projects: ["projects"] as const,
    project: (id: string) => ["projects", "detail", id] as const,
    tasks: (projectId: string) => ["tasks", projectId] as const,
    myTasks: ["my-tasks"] as const,
    users: ["users"] as const,
}