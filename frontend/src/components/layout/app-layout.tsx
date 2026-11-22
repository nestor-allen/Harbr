import type { ReactNode } from "react"
import { Separator } from "@/components/ui/separator"
import { SidebarInset, SidebarProvider, SidebarTrigger } from "@/components/ui/sidebar"
import { AppSidebar } from "./app-sidebar"

export function AppLayout({ children }: { children: ReactNode }) {
    return (
        <SidebarProvider>
            <AppSidebar />
            <SidebarInset className="bg-gray-50">
                <div className="flex h-12 items-center gap-2 border-b bg-white px-4">
                    <SidebarTrigger />
                    <Separator orientation="vertical" className="h-4" />
                </div>
                {children}
            </SidebarInset>
        </SidebarProvider>
    )
}