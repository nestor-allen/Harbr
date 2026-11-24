import { useState } from "react"
import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { displayName, userInitials } from "@/lib/format"
import { useUsers } from "../api/get-users"
import { InviteMemberDialog } from "./invite-member-dialog"

export function MemberList() {
    const { data: users, isLoading, isError, refetch } = useUsers()
    const me = useAuthStore((s) => s.user)
    const [inviteOpen, setInviteOpen] = useState(false)

    // Cosmetic only: the API returns 403 for anyone who isn't Owner or Admin.
    const canInvite = me?.role === "Owner" || me?.role === "Admin"

    return (
        <section
            className="flex flex-col gap-4"
            aria-labelledby="members-heading"
        >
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

            {users && (
                <ul className="flex flex-col gap-2">
                    {users.map((user) => {
                        const name = displayName(user)
                        const showEmail = name !== user.email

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
                                                {user.userId === me?.userId && (
                                                    <span className="text-muted-foreground">
                                                        {" "}
                                                        (you)
                                                    </span>
                                                )}
                                            </p>
                                            {showEmail && (
                                                <p className="truncate text-xs text-muted-foreground">
                                                    {user.email}
                                                </p>
                                            )}
                                        </div>
                                        <Badge variant="secondary">
                                            {user.role}
                                        </Badge>
                                    </CardContent>
                                </Card>
                            </li>
                        )
                    })}
                </ul>
            )}

            <InviteMemberDialog
                open={inviteOpen}
                onOpenChange={setInviteOpen}
            />
        </section>
    )
}