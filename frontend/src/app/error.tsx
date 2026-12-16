"use client";

import { Button } from "@/components/ui/form";

export default function ErrorPage({ retry }: { retry: () => void }) {
  return (
    <main className="mx-auto flex max-w-sm flex-col items-start gap-4 px-6 py-24">
      <h1 className="text-2xl font-semibold">Pulse is unavailable</h1>
      <p>The request could not be completed. Try again in a moment.</p>
      <Button onClick={() => retry()}>Try again</Button>
    </main>
  );
}
