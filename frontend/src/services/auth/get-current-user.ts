import { cache } from "react";
import { callApi } from "@/services/api";
import type { User } from "@/services/users/types";

/** Asks the API once per request, so a revoked session stops working at once. */
export const getCurrentUser = cache(async (): Promise<User> => {
  const response = await callApi("/api/auth/me");

  return (await response.json()) as User;
});
