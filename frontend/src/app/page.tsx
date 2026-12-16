import { Suspense } from "react";
import { PlatformStatus } from "@/components/platform/platform-status";

export default function Home() {
  return (
    <main className="mx-auto flex max-w-md flex-col gap-6 px-6 py-24">
      <header>
        <h1 className="text-3xl font-semibold">Pulse</h1>
        <p className="mt-2 text-neutral-600 dark:text-neutral-400">
          Application monitoring and incident diagnostics.
        </p>
      </header>
      <Suspense fallback={<p>Checking platform status…</p>}>
        <PlatformStatus />
      </Suspense>
    </main>
  );
}
