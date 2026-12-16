"use server";

import { refresh } from "next/cache";
import { callApi } from "@/services/api";
import type { FormState, User } from "./types";

// The API authorizes and validates every one of these calls.

export async function createUser(
  _previous: FormState,
  formData: FormData,
): Promise<FormState> {
  const values = {
    email: text(formData, "email"),
    name: text(formData, "name"),
    role: text(formData, "role"),
  };
  const response = await callApi("/api/users", {
    method: "POST",
    body: { ...values, password: text(formData, "password") },
  });

  const state = await toFormState(response, `${values.email} was created.`);
  return state.errors ? { ...state, values } : state;
}

export async function updateUser(
  user: Pick<User, "id" | "isActive">,
  _previous: FormState,
  formData: FormData,
): Promise<FormState> {
  const response = await callApi(userPath(user.id), {
    method: "PUT",
    body: {
      name: text(formData, "name"),
      role: text(formData, "role"),
      isActive: user.isActive,
    },
  });

  return toFormState(response, "Changes saved.");
}

export async function setUserActive(
  user: Pick<User, "id" | "name" | "role">,
  isActive: boolean,
): Promise<FormState> {
  const response = await callApi(userPath(user.id), {
    method: "PUT",
    body: { name: user.name, role: user.role, isActive },
  });

  return toFormState(response, isActive ? "User activated." : "User deactivated.");
}

export async function resetUserPassword(
  userId: string,
  _previous: FormState,
  formData: FormData,
): Promise<FormState> {
  const response = await callApi(`${userPath(userId)}/password`, {
    method: "PUT",
    body: { password: text(formData, "password") },
  });

  return toFormState(response, "Password changed.");
}

function userPath(id: string): string {
  return `/api/users/${encodeURIComponent(id)}`;
}

function text(formData: FormData, name: string): string {
  return String(formData.get(name) ?? "");
}

async function toFormState(
  response: Response,
  success: string,
): Promise<FormState> {
  if (response.ok) {
    refresh();
    return { success };
  }

  if (response.status === 400) {
    const problem = (await response.json().catch(() => null)) as {
      errors?: Record<string, string[]>;
    } | null;
    if (problem?.errors) {
      return { errors: problem.errors };
    }
  }

  const message =
    response.status === 403
      ? "You do not have permission to do this."
      : response.status === 404
        ? "This user no longer exists."
        : "The request could not be completed.";
  return { errors: { form: [message] } };
}
