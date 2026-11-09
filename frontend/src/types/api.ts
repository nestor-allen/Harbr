export interface User {
    userId: string;
    email: string;
    tenantId: string;
    role: string;
}

export interface Project {
    id: string;
    name: string;
    description: string;
    createdAt: string;
    taskCount: number;
    todoCount: number;
    inProgressCount: number;
    doneCount: number;
}

export interface Task {
    id: string;
    title: string
    description: string;
    status: 0 | 1 | 2;
    priority: 0 | 1 | 2;
    assignedTo: string | null;
    dueDate: string | null;
    isCompleted: boolean;
    createdAt: string;
    updatedAt: string;
    projectId: string;
}

export interface MyTask {
    id: string;
    title: string;
    description: string;
    status: 0 | 1 | 2;
    priority: 0 | 1 | 2;
    dueDate: string | null;
    projectId: string;
    isOverdue: boolean;
}

export const StatusLabel: Record<number, string> = {
  0: 'Todo',
  1: 'In Progress',
  2: 'Done',
};

export const PriorityLabel: Record<number, string> = {
  0: 'Low',
  1: 'Medium',
  2: 'High',
};