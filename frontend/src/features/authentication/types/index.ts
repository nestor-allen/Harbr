import type { User } from "@/types/api";

export interface AuthState {
    token: string | null;
    user: User | null;
}

export interface LoginInput {
  email: string
  password: string
}

export interface LoginResponse {
  token: string
  userId: string
  tenantId: string
  email: string
  role: string
}

export interface SignUpInput {
  companyName: string,
  subdomain: string,
  adminEmail: string,
  adminPassword: string,
}