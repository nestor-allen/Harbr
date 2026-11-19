import api from "@/lib/axios";
import type { SignUpInput } from "../types";

export async function signUp(input: SignUpInput): Promise<void> {
    await api.post("/api/auth/register-tenant", input)
}