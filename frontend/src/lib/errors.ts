import axios from "axios"

export function getErrorMessage(
    err: unknown,
    fallback = "Something went wrong. Please try again."
) {
    if (axios.isAxiosError(err)) {
        const title = err.response?.data?.title
        if (typeof title === "string") return title
    }
    return fallback
}