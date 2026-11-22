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

export function getInitials(email: string) {
    return email.slice(0, 2).toUpperCase()
}