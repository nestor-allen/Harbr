import api from "@/lib/axios"
import type { ResetPasswordInput } from "../types"

export async function resetPassword(input: ResetPasswordInput): Promise<void> {
    await api.post("/api/auth/reset-password", input)
}