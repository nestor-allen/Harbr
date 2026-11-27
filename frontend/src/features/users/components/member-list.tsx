import { useState } from "react"
import { FormError } from "@/components/form-error"
import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { getErrorMessage } from "@/lib/errors"
import { displayName, userInitials } from "@/lib/format"
import type { RoleName } from "@/types/index"
import { useUsers } from "../api/get-users"
import { useUpdateUserRole } from "../api/update-user-role"
import { InviteMemberDialog } from "./invite-member-dialog"
import { RoleSelect } from "./role-select"

export function MemberList() {
    const { data: users, isLoading, isError, refetch } = useUsers()
    const me = useAuthStore((s) => s.user)
    const updateRole = useUpdateUserRole()
    const [inviteOpen, setInviteOpen] = useState(false)
    const [roleError, setRoleError] = useState<string | null>(null)

    const canInvite = me?.role === "Owner" || me?.role === "Admin"
    const canManageRoles = me?.role === "Owner"

    async function handleRoleChange(userId: string, role: RoleName) {
        setRoleError(null)
        try {
            await updateRole.mutateAsync({ userId, role })
        } catch (err) {
            setRoleError(getErrorMessage(err, "Couldn't change that role."))
        }
    }

    return (
        <section className="flex flex-col gap-4" aria-labelledby="members-heading">
            <div className="flex items-center justify-between">
                <h3 id="members-heading" className="text-base font-semibold">
                    Members
                </h3>
                {canInvite && (
                    <Button size="sm" onClick={() => setInviteOpen(true)}>
                        + Invite
                    </Button>
                )}
            </div>

            {isLoading && (
                <div className="flex flex-col gap-2" aria-busy="true">
                    {[0, 1, 2].map((i) => (
                        <Skeleton key={i} className="h-16 rounded-xl" />
                    ))}
                </div>
            )}

            {isError && (
                <Card>
                    <CardContent className="text-center">
                        <p className="text-sm text-muted-foreground">
                            Couldn't load your team.
                        </p>
                        <Button
                            size="sm"
                            variant="outline"
                            className="mt-4"
                            onClick={() => refetch()}
                        >
                            Try again
                        </Button>
                    </CardContent>
                </Card>
            )}
            <FormError message={roleError} />

            {users && (
                <ul className="flex flex-col gap-2">
                    {users.map((user) => {
                        const name = displayName(user)
                        const isMe = user.userId === me?.userId
                        const pending =
                            updateRole.isPending &&
                            updateRole.variables?.userId === user.userId

                        return (
                            <li key={user.userId}>
                                <Card className="gap-0 py-3">
                                    <CardContent className="flex items-center gap-3 px-4">
                                        <Avatar className="size-9">
                                            <AvatarFallback className="bg-primary text-xs font-bold text-primary-foreground">
                                                {userInitials(user)}
                                            </AvatarFallback>
                                        </Avatar>
                                        <div className="min-w-0 flex-1">
                                            <p className="truncate text-sm font-medium">
                                                {name}
                                                {isMe && (
                                                    <span className="text-muted-foreground">
                                                        {" "}
                                                        (you)
                                                    </span>
                                                )}
                                            </p>
                                            {name !== user.email && (
                                                <p className="truncate text-xs text-muted-foreground">
                                                    {user.email}
                                                </p>
                                            )}
                                        </div>
                                        {canManageRoles && !isMe ? (
                                            <RoleSelect
                                                value={user.role}
                                                disabled={pending}
                                                aria-label={`Role for ${name}`}
                                                onChange={(role) =>
                                                    handleRoleChange(user.userId, role)
                                                }
                                            />
                                        ) : (
                                            <Badge variant="secondary">{user.role}</Badge>
                                        )}
                                    </CardContent>
                                </Card>
                            </li>
                        )
                    })}
                </ul>
            )}

            <InviteMemberDialog open={inviteOpen} onOpenChange={setInviteOpen} />
        </section>
    )
}