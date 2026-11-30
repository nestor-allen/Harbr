import type { User } from "@/types";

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
  firstName: string
  lastName: string
  fullName: string
}

export interface SignUpInput {
  companyName: string
  subdomain: string
  firstName: string
  lastName: string
  adminEmail: string
  adminPassword: string
}

export interface ResetPasswordInput {
    token: string
    newPassword: string
    confirmPassword: string
}