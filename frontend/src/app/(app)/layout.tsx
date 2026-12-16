import Link from "next/link";
import { Suspense } from "react";
import { SessionMenu } from "@/components/auth/session-menu";

export default function AppLayout({ children }: LayoutProps<"/">) {
  return (
    <>
      <header className="mx-auto flex min-h-16 max-w-3xl items-center justify-between px-6">
        <Link href="/" className="text-lg font-semibold">
          Pulse
        </Link>
        <Suspense>
          <SessionMenu />
        </Suspense>
      </header>
      <main className="mx-auto flex max-w-3xl flex-col gap-8 px-6 py-10">
        {children}
      </main>
    </>
  );
}
