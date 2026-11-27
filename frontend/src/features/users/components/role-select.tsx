import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"
import { ROLE_NAMES, type RoleName } from "@/types/index"

const items = ROLE_NAMES.map((r) => ({ value: r, label: r }))

interface Props {
    value: string
    onChange: (role: RoleName) => void
    disabled?: boolean
    "aria-label"?: string
}

export function RoleSelect({ value, onChange, disabled, ...rest }: Props) {
    return (
        <Select
            items={items}
            value={value}
            disabled={disabled}
            onValueChange={(next) => {
                if (next !== null) onChange(next as RoleName)
            }}
        >
            <SelectTrigger className="w-28" aria-label={rest["aria-label"]}>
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