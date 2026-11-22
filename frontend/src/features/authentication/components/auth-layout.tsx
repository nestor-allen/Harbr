import type { ReactNode } from "react"

interface Props {
    tagline: string
    children: ReactNode
}

export function AuthLayout({ tagline, children }: Props) {
    return (
        <div className="flex min-h-screen items-center justify-center bg-gray-50 py-12">
            <div className="w-full max-w-md px-4">
                <div className="mb-8 text-center">
                    <h1 className="text-3xl font-bold tracking-tight text-gray-900">
                        Harbr
                    </h1>
                    <p className="mt-1 text-gray-500">{tagline}</p>
                </div>
                {children}
            </div>
        </div>
    )
}