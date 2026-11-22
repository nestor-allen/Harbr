import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"
import { PriorityLabel, TaskPriority } from "@/types/api"

const items = Object.values(TaskPriority).map((p) => ({
    value: String(p),
    label: PriorityLabel[p],
}))

interface Props {
    id?: string
    value: string
    onChange: (value: string) => void
}

export function PrioritySelect({ id, value, onChange }: Props) {
    return (
        <Select
            items={items}
            value={value}
            onValueChange={(next) => {
                if (next !== null) onChange(next)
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