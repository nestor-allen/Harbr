export interface User {
    userId: string
    email: string
    tenantId: string
    role: string
    firstName: string
    lastName: string
    fullName: string
}

export interface TenantUser {
    userId: string
    email: string
    role: string
    firstName: string
    lastName: string
    fullName: string
}

export const TaskStatus = { Todo: 0, InProgress: 1, Done: 2 } as const
export type TaskStatus = (typeof TaskStatus)[keyof typeof TaskStatus]

export const TaskPriority = { Low: 0, Medium: 1, High: 2 } as const
export type TaskPriority = (typeof TaskPriority)[keyof typeof TaskPriority]

export const StatusLabel: Record<TaskStatus, string> = {
    [TaskStatus.Todo]: "Todo",
    [TaskStatus.InProgress]: "In Progress",
    [TaskStatus.Done]: "Done",
}

export const PriorityLabel: Record<TaskPriority, string> = {
    [TaskPriority.Low]: "Low",
    [TaskPriority.Medium]: "Medium",
    [TaskPriority.High]: "High",
}

export interface Project {
    id: string
    name: string
    description: string
    createdAt: string
    taskCount: number
    todoCount: number
    inProgressCount: number
    doneCount: number
}

export interface Task {
    id: string
    title: string
    description: string
    status: TaskStatus
    priority: TaskPriority
    assignedTo: string | null
    dueDate: string | null
    isCompleted: boolean
    createdAt: string
    updatedAt: string
    projectId: string
}

export interface MyTask {
    id: string
    title: string
    description: string
    status: TaskStatus
    priority: TaskPriority
    dueDate: string | null
    projectId: string
    isOverdue: boolean
}

export const UserRole = { Owner: 0, Admin: 1, Member: 2 } as const
export type RoleName = keyof typeof UserRole
export const ROLE_NAMES = Object.keys(UserRole) as RoleName[]