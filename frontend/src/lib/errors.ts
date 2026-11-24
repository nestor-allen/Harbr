import axios from "axios"

export function getErrorMessage(
    err: unknown,
    fallback = "Something went wrong. Please try again."
) {
    if (axios.isAxiosError(err)) {
        const data = err.response?.data
        if (typeof data?.title === "string") return data.title
        if (typeof data?.message === "string") return data.message
    }
    return fallback
}