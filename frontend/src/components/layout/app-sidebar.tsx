import { ChevronsUpDown, LayoutDashboard, LogOut, Users } from "lucide-react"
import { Link, useLocation } from "react-router-dom"

import { Avatar, AvatarFallback } from "@/components/ui/avatar"
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuGroup,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import {
    Sidebar,
    SidebarContent,
    SidebarFooter,
    SidebarGroup,
    SidebarGroupContent,
    SidebarHeader,
    SidebarMenu,
    SidebarMenuButton,
    SidebarMenuItem,
    SidebarRail,
} from "@/components/ui/sidebar"
import { useLogout } from "@/features/authentication/hooks/use-logout"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { getInitials } from "@/lib/format"

const NAV_ITEMS = [
    { to: "/dashboard", label: "Dashboard", icon: LayoutDashboard },
    { to: "/team", label: "Team", icon: Users },
]

export function AppSidebar() {
    const { pathname } = useLocation()
    const user = useAuthStore((s) => s.user)
    const logout = useLogout()

    return (
        <Sidebar>
            <SidebarHeader className="border-b px-5 py-4">
                <Link
                    to="/dashboard"
                    className="rounded-md focus-visible:ring-2 focus-visible:ring-ring focus-visible:outline-none"
                >
                    <h1 className="text-xl font-bold tracking-tight text-primary">
                        Harbr
                    </h1>
                </Link>
                <p className="text-xs text-muted-foreground">
                    Project management
                </p>
            </SidebarHeader>

            <SidebarContent>
                <SidebarGroup>
                    <SidebarGroupContent>
                        <SidebarMenu>
                            {NAV_ITEMS.map((item) => (
                                <SidebarMenuItem key={item.to}>
                                    <SidebarMenuButton
                                        isActive={pathname.startsWith(item.to)}
                                        render={
                                            <Link to={item.to}>
                                                <item.icon />
                                                <span>{item.label}</span>
                                            </Link>
                                        }
                                    />
                                </SidebarMenuItem>
                            ))}
                        </SidebarMenu>
                    </SidebarGroupContent>
                </SidebarGroup>
            </SidebarContent>

            <SidebarFooter className="border-t">
                <SidebarMenu>
                    <SidebarMenuItem>
                        <DropdownMenu>
                            <DropdownMenuTrigger
                                render={
                                    <SidebarMenuButton size="lg">
                                        <Avatar className="size-8">
                                            <AvatarFallback className="bg-primary text-xs font-bold text-primary-foreground">
                                                {user?.email
                                                    ? getInitials(user.email)
                                                    : "U"}
                                            </AvatarFallback>
                                        </Avatar>
                                        <div className="grid flex-1 text-left leading-tight">
                                            <span className="truncate text-sm font-medium">
                                                {user?.email}
                                            </span>
                                            <span className="truncate text-xs text-muted-foreground">
                                                {user?.role}
                                            </span>
                                        </div>
                                        <ChevronsUpDown className="ml-auto size-4" />
                                    </SidebarMenuButton>
                                }
                            />
                            <DropdownMenuContent
                                side="top"
                                align="start"
                                className="w-(--anchor-width)"
                            >
                                <DropdownMenuGroup>
                                    <DropdownMenuLabel className="truncate font-normal">
                                        {user?.email}
                                    </DropdownMenuLabel>
                                </DropdownMenuGroup>
                                <DropdownMenuSeparator />
                                <DropdownMenuItem onClick={logout}>
                                    <LogOut />
                                    Sign out
                                </DropdownMenuItem>
                            </DropdownMenuContent>
                        </DropdownMenu>
                    </SidebarMenuItem>
                </SidebarMenu>
            </SidebarFooter>

            <SidebarRail />
        </Sidebar>
    )
}
