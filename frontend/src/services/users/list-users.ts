import { callApi } from "@/services/api";
import type { User } from "./types";

/** Returns null when the signed-in user is not an administrator. */
export async function listUsers(): Promise<User[] | null> {
  const response = await callApi("/api/users");
  if (response.status === 403) {
    return null;
  }

  return (await response.json()) as User[];
}
