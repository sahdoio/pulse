"use server";

import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { apiUrl, callApi, sessionCookie } from "@/services/api";

export type LoginState = { error?: string; email?: string };

export async function login(
  _previous: LoginState,
  formData: FormData,
): Promise<LoginState> {
  const email = String(formData.get("email") ?? "");
  const password = String(formData.get("password") ?? "");

  let response: Response;
  try {
    response = await fetch(`${apiUrl}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ email, password }),
      signal: AbortSignal.timeout(5000),
    });
  } catch {
    return { error: "Pulse is unavailable. Try again in a moment.", email };
  }

  if (response.status === 400 || response.status === 401) {
    return { error: "Invalid email or password.", email };
  }

  const session = readSession(response);
  if (!response.ok || !session) {
    return { error: "Pulse is unavailable. Try again in a moment.", email };
  }

  // No expiry here: the API ends the session, and the browser drops it on exit.
  (await cookies()).set(sessionCookie, session, {
    httpOnly: true,
    sameSite: "lax",
    secure: process.env.NODE_ENV === "production",
    path: "/",
  });
  redirect("/");
}

export async function logout(): Promise<void> {
  await callApi("/api/auth/logout", { method: "POST" });
  (await cookies()).delete(sessionCookie);
  redirect("/login");
}

function readSession(response: Response): string | undefined {
  const prefix = `${sessionCookie}=`;

  return response.headers
    .getSetCookie()
    .find((cookie) => cookie.startsWith(prefix))
    ?.slice(prefix.length)
    .split(";")[0];
}
