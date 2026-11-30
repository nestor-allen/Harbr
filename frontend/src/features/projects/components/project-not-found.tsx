import { Link } from "react-router-dom"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"

export function ProjectNotFound() {
    return (
        <Card className="mx-auto max-w-md">
            <CardContent className="text-center">
                <h2 className="text-lg font-semibold">Project not found</h2>
                <p className="mt-1 text-sm text-muted-foreground">
                    It may have been deleted, or you may not have access to it.
                </p>
                <Button
                    size="sm"
                    className="mt-4"
                    nativeButton={false}
                    render={<Link to="/dashboard" />}
                >
                    Back to dashboard
                </Button>
            </CardContent>
        </Card>
    )
}