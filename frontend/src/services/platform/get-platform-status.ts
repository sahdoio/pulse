export type PlatformStatus = {
  status: "healthy" | "unhealthy";
  database: "available" | "unavailable";
  checkedAt: string;
};

const apiUrl = process.env.PULSE_API_URL ?? "http://localhost:5080";

/** Returns null when the API cannot be reached or does not answer as expected. */
export async function getPlatformStatus(): Promise<PlatformStatus | null> {
  try {
    const response = await fetch(`${apiUrl}/api/status`, {
      signal: AbortSignal.timeout(5000),
    });

    // 503 is a valid answer: the API is up and reports an unhealthy dependency.
    if (!response.ok && response.status !== 503) {
      return null;
    }

    return (await response.json()) as PlatformStatus;
  } catch {
    return null;
  }
}
