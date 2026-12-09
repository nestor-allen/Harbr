import { Link, Navigate } from "react-router-dom"
import { KanbanSquare, Building2, ShieldCheck, Users } from "lucide-react"
import { Button } from "@/components/ui/button"
import {
    Card,
    CardDescription,
    CardHeader,
    CardTitle,
} from "@/components/ui/card"
import { useAuthStore } from "@/features/authentication/store/auth-store"

const FEATURES = [
    {
        icon: KanbanSquare,
        title: "Kanban boards",
        description:
            "Drag tasks between Todo, In Progress and Done, with filters by assignee and priority.",
    },
    {
        icon: Building2,
        title: "Private workspaces",
        description:
            "Every company gets its own isolated workspace. Data never crosses between teams.",
    },
    {
        icon: Users,
        title: "Invite your team",
        description:
            "Send email invites, assign tasks to teammates and see everything assigned to you.",
    },
    {
        icon: ShieldCheck,
        title: "Roles and permissions",
        description:
            "Owners, Admins and Members, each with the access they need and nothing more.",
    },
]

export default function LandingPage() {
    const token = useAuthStore((s) => s.token)

    if (token) return <Navigate to="/dashboard" replace />

    return (
        <div className="min-h-screen bg-gray-50">
            <header className="mx-auto flex max-w-5xl items-center justify-between px-4 py-4">
                <span className="text-xl font-bold tracking-tight text-primary">
                    Harbr
                </span>
                <nav className="flex items-center gap-2" aria-label="Account">
                    <Button
                        variant="ghost"
                        size="sm"
                        nativeButton={false}
                        render={<Link to="/login" />}
                    >
                        Sign in
                    </Button>
                    <Button
                        size="sm"
                        nativeButton={false}
                        render={<Link to="/register" />}
                    >
                        Get started
                    </Button>
                </nav>
            </header>

            <main>
                <section className="mx-auto max-w-3xl px-4 py-16 text-center md:py-24">
                    <h1 className="text-4xl font-bold tracking-tight text-gray-900 md:text-5xl">
                        Project management for teams that move fast
                    </h1>
                    <p className="mx-auto mt-4 max-w-xl text-lg text-gray-500">
                        Plan projects, track tasks on a Kanban board and keep
                        your whole team in one private workspace.
                    </p>
                    <div className="mt-8 flex flex-col items-center justify-center gap-3 sm:flex-row">
                        <Button
                            size="lg"
                            nativeButton={false}
                            render={<Link to="/register" />}
                        >
                            Create your workspace
                        </Button>
                        <Button
                            size="lg"
                            variant="outline"
                            nativeButton={false}
                            render={<Link to="/login" />}
                        >
                            Sign in
                        </Button>
                    </div>
                </section>

                <section
                    className="mx-auto max-w-5xl px-4 pb-16"
                    aria-labelledby="features-heading"
                >
                    <h2 id="features-heading" className="sr-only">
                        Features
                    </h2>
                    <div className="grid gap-4 sm:grid-cols-2">
                        {FEATURES.map(({ icon: Icon, title, description }) => (
                            <Card key={title}>
                                <CardHeader>
                                    <Icon
                                        className="mb-2 size-6 text-primary"
                                        aria-hidden="true"
                                    />
                                    <CardTitle>{title}</CardTitle>
                                    <CardDescription>
                                        {description}
                                    </CardDescription>
                                </CardHeader>
                            </Card>
                        ))}
                    </div>
                </section>
            </main>

            <footer className="border-t bg-white py-6 text-center text-sm text-gray-500">
                Harbr · Built with .NET, React and PostgreSQL
            </footer>
        </div>
    )
}