import { cookies } from "next/headers";
import { redirect } from "next/navigation";

export const apiUrl = process.env.PULSE_API_URL ?? "http://localhost:5080";

/** The API issues this cookie; the browser keeps it on the frontend's own origin. */
export const sessionCookie = "pulse_session";

type ApiRequest = {
  method?: "GET" | "POST" | "PUT";
  body?: unknown;
};

/**
 * Calls the API as the signed-in user. Sends visitors without a valid session to
 * the login page and throws when the API fails, so callers handle the other answers.
 */
export async function callApi(
  path: string,
  { method = "GET", body }: ApiRequest = {},
): Promise<Response> {
  const session = (await cookies()).get(sessionCookie)?.value;
  if (!session) {
    redirect("/login");
  }

  const response = await fetch(`${apiUrl}${path}`, {
    method,
    headers: {
      Cookie: `${sessionCookie}=${session}`,
      ...(body !== undefined && { "Content-Type": "application/json" }),
    },
    body: body === undefined ? undefined : JSON.stringify(body),
    signal: AbortSignal.timeout(5000),
  });

  if (response.status === 401) {
    redirect("/login");
  }
  if (response.status >= 500) {
    throw new Error(`The API answered ${response.status} to ${method} ${path}.`);
  }

  return response;
}
