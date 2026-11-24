import api from "@/lib/axios"

export interface AcceptInviteInput {
    token: string
    firstName: string
    lastName: string
    password: string
}

export interface AcceptInviteResponse {
    email: string
    tenantId: string
    message: string
}

export async function acceptInvite(
    input: AcceptInviteInput
): Promise<AcceptInviteResponse> {
    const res = await api.post<AcceptInviteResponse>(
        "/api/users/accept-invite",
        input
    )
    return res.data
}