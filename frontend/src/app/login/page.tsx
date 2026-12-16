import type { Metadata } from "next";
import { LoginForm } from "@/components/auth/login-form";

export const metadata: Metadata = { title: "Sign in · Pulse" };

export default function LoginPage() {
  return (
    <main className="mx-auto flex max-w-sm flex-col gap-6 px-6 py-24">
      <header>
        <h1 className="text-3xl font-semibold">Pulse</h1>
        <p className="mt-2 text-neutral-600 dark:text-neutral-400">
          Application monitoring and incident diagnostics.
        </p>
      </header>
      <LoginForm />
    </main>
  );
}
