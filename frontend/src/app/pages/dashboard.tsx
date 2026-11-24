import { AppLayout } from "@/components/layout/app-layout"
import { useAuthStore } from "@/features/authentication/store/auth-store"
import { ProjectList } from "@/features/projects/components/project-list"
import { MyTasksList } from "@/features/tasks/components/my-tasks-list"

export default function Dashboard() {
    const user = useAuthStore((s) => s.user)
    const displayName = user?.fullName

    return (
        <AppLayout>
            <div className="p-8">
                <header className="mb-8">
                    <h2 className="text-2xl font-bold tracking-tight">
                        Good to see you{displayName ? `, ${displayName}` : ""}
                    </h2>
                    <p className="mt-1 text-muted-foreground">
                        Here's what's happening across your workspace.
                    </p>
                </header>

                <div className="grid gap-6 lg:grid-cols-3">
                    <div className="lg:col-span-2">
                        <ProjectList />
                    </div>
                    <MyTasksList />
                </div>
            </div>
        </AppLayout>
    )
}