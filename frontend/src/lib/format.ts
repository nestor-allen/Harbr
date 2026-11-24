export function toIsoDate(value: string): string | null {
    return value ? new Date(`${value}T00:00:00Z`).toISOString() : null
}

export function formatDate(dateStr: string | null) {
    if (!dateStr) return null
    return new Date(dateStr).toLocaleDateString("en-US", {
        month: "short",
        day: "numeric",
        timeZone: "UTC",
    })
}

export function getInitials(value: string): string {
    const trimmed = value.trim()
    if (!trimmed) return ""

    if (trimmed.includes("@") || !trimmed.includes(" ")) {
        return trimmed.slice(0, 2).toUpperCase()
    }

    const parts = trimmed.split(/\s+/)
    return `${parts[0][0]}${parts[parts.length - 1][0]}`.toUpperCase()
}

interface Nameable {
    firstName?: string | null
    lastName?: string | null
    email: string
}

export function displayName(user: Nameable) {
    const name = `${user.firstName ?? ""} ${user.lastName ?? ""}`.trim()
    return name || user.email
}

export function shortName(user: Nameable) {
    return user.firstName?.trim() || user.email.split("@")[0]
}


export function userInitials(user: Nameable) {
    const first = user.firstName?.trim()[0]
    const last = user.lastName?.trim()[0]
    return first && last
        ? (first + last).toUpperCase()
        : user.email.slice(0, 2).toUpperCase()
}