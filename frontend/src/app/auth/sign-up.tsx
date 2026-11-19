import SignUpForm from "@/features/authentication/components/sign-up-form";
import { useNavigate } from "react-router-dom";


export default function SignUp() {
    const navigate = useNavigate()
    return (
        <div className="flex min-h-screen w-full items-center justify-center">
            <SignUpForm onSuccess={() => navigate('/login')}/>
        </div>
    )
}
