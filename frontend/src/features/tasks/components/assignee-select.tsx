import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { useUsers } from "../api/get-users"
import { displayName } from "@/lib/format"

export const UNASSIGNED = "__unassigned__"

interface Props {
    id?: string
    value: string | null
    onChange: (assignedTo: string | null) => void
    disabled?: boolean
}

export function AssigneeSelect({ id, value, onChange, disabled }: Props) {
    const { data: users = [] } = useUsers()
    const me = useAuthStore((s) => s.user?.userId)

    const items = [
        { value: UNASSIGNED, label: "Unassigned" },
        ...users.map((u) => ({
            value: u.userId,
            label: u.userId === me ? `${displayName(u)} (you)` : displayName(u),
        })),
    ]

    return (
        <Select
            items={items}
            value={value ?? UNASSIGNED}
            disabled={disabled}
            onValueChange={(next) => {
                if (next === null) return
                onChange(next === UNASSIGNED ? null : next)
            }}
        >
            <SelectTrigger id={id} className="w-full">
                <SelectValue />
            </SelectTrigger>
            <SelectContent>
                {items.map((item) => (
                    <SelectItem key={item.value} value={item.value}>
                        {item.label}
                    </SelectItem>
                ))}
            </SelectContent>
        </Select>
    )
}
