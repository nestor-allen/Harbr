import api from '@/lib/axios'
import type { LoginInput, LoginResponse } from "../types";

export async function login(input: LoginInput): Promise<LoginResponse> {
    const res = await api.post<LoginResponse>('/api/auth/login',input)
    return res.data
}