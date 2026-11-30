import api from "@/lib/axios"

export async function forgotPassword(input: { email: string }): Promise<void> {
    await api.post("/api/auth/forgot-password", input)
}