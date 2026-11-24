import { AppLayout } from "@/components/layout/app-layout"
import { MemberList } from "@/features/users/components/member-list"

export default function TeamPage() {
    return (
        <AppLayout>
            <div className="p-8">
                <header className="mb-8">
                    <h2 className="text-2xl font-bold tracking-tight">Team</h2>
                    <p className="mt-1 text-muted-foreground">
                        People in your workspace.
                    </p>
                </header>
                <div className="max-w-2xl">
                    <MemberList />
                </div>
            </div>
        </AppLayout>
    )
}