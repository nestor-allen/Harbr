import type { Project } from "@/types/api"

export interface CreateProjectInput {
    name: string
    description: string
}

export interface UpdateProjectInput {
    projectId: string
    name: string
    description: string
}

export interface ProjectsResponse {
    projects: Project[]
    totalCount: number
    page: number
    pageSize: number
}