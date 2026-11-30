import { X } from "lucide-react"
import { Button } from "@/components/ui/button"
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { useUsers } from "@/features/users/api/get-users"
import { displayName } from "@/lib/format"
import { PriorityLabel, TaskPriority, type Task } from "@/types/index"

export interface BoardFilterValues {
    assignee: string // "all" | "me" | "unassigned" | a user id
    priority: string // "all" | "0" | "1" | "2"
}

export const DEFAULT_FILTERS: BoardFilterValues = {
    assignee: "all",
    priority: "all",
}

export function hasActiveFilters(f: BoardFilterValues) {
    return f.assignee !== "all" || f.priority !== "all"
}

export function matchesFilters(
    task: Task,
    filters: BoardFilterValues,
    userId: string | undefined
) {
    const { assignee, priority } = filters

    if (priority !== "all" && String(task.priority) !== priority) return false

    switch (assignee) {
        case "all":
            return true
        case "unassigned":
            return !task.assignedTo
        case "me":
            return !!userId && task.assignedTo === userId
        default:
            return task.assignedTo === assignee
    }
}

interface Props {
    value: BoardFilterValues
    onChange: (value: BoardFilterValues) => void
}

export function BoardFilters({ value, onChange }: Props) {
    const { data: users = [] } = useUsers()
    const me = useAuthStore((s) => s.user?.userId)

    const assigneeItems = [
        { value: "all", label: "Everyone" },
        { value: "me", label: "Assigned to me" },
        { value: "unassigned", label: "Unassigned" },
        ...users
            .filter((u) => u.userId !== me)
            .map((u) => ({ value: u.userId, label: displayName(u) })),
    ]

    const priorityItems = [
        { value: "all", label: "All priorities" },
        ...Object.values(TaskPriority).map((p) => ({
            value: String(p),
            label: PriorityLabel[p],
        })),
    ]

    return (
        <div className="mb-6 flex flex-wrap items-center gap-2">
            <Select
                items={assigneeItems}
                value={value.assignee}
                onValueChange={(next) => {
                    if (next !== null) onChange({ ...value, assignee: next })
                }}
            >
                <SelectTrigger className="w-48" aria-label="Filter by assignee">
                    <SelectValue />
                </SelectTrigger>
                <SelectContent>
                    {assigneeItems.map((item) => (
                        <SelectItem key={item.value} value={item.value}>
                            {item.label}
                        </SelectItem>
                    ))}
                </SelectContent>
            </Select>

            <Select
                items={priorityItems}
                value={value.priority}
                onValueChange={(next) => {
                    if (next !== null) onChange({ ...value, priority: next })
                }}
            >
                <SelectTrigger className="w-40" aria-label="Filter by priority">
                    <SelectValue />
                </SelectTrigger>
                <SelectContent>
                    {priorityItems.map((item) => (
                        <SelectItem key={item.value} value={item.value}>
                            {item.label}
                        </SelectItem>
                    ))}
                </SelectContent>
            </Select>

            {hasActiveFilters(value) && (
                <Button
                    variant="ghost"
                    size="sm"
                    onClick={() => onChange(DEFAULT_FILTERS)}
                >
                    <X className="h-4 w-4" />
                    Clear
                </Button>
            )}
        </div>
    )
}