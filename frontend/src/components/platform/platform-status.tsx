import { connection } from "next/server";
import { getPlatformStatus } from "@/services/platform/get-platform-status";

export async function PlatformStatus() {
  await connection();
  const platform = await getPlatformStatus();

  return (
    <dl className="divide-y divide-neutral-200 rounded-lg border border-neutral-200 dark:divide-neutral-800 dark:border-neutral-800">
      <StatusRow label="API" available={platform !== null} />
      <StatusRow
        label="Database"
        available={platform?.database === "available"}
      />
    </dl>
  );
}

function StatusRow({ label, available }: { label: string; available: boolean }) {
  return (
    <div className="flex items-center justify-between px-4 py-3">
      <dt>{label}</dt>
      <dd
        className={
          available
            ? "text-green-700 dark:text-green-400"
            : "text-red-700 dark:text-red-400"
        }
      >
        {available ? "Available" : "Unavailable"}
      </dd>
    </div>
  );
}
