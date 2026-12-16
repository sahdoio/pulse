import { Suspense } from "react";
import { PlatformStatus } from "@/components/platform/platform-status";

export default function Home() {
  return (
    <>
      <h1 className="text-2xl font-semibold">Platform status</h1>
      <Suspense fallback={<p>Checking platform status…</p>}>
        <PlatformStatus />
      </Suspense>
    </>
  );
}
