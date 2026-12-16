"use client";

import { useActionState } from "react";
import {
  Button,
  Messages,
  SelectField,
  TextField,
} from "@/components/ui/form";
import {
  resetUserPassword,
  setUserActive,
  updateUser,
} from "@/services/users/actions";
import type { User } from "@/services/users/types";

export function UserItem({ user, isSelf }: { user: User; isSelf: boolean }) {
  const [status, toggleActive, toggling] = useActionState(
    () => setUserActive(user, !user.isActive),
    {},
  );

  return (
    <li className="px-4 py-3">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <p>
            {user.name}
            {isSelf && " (you)"}
          </p>
          <p className="text-sm text-neutral-600 dark:text-neutral-400">
            {user.email} ·{" "}
            {user.role === "administrator" ? "Administrator" : "User"} ·{" "}
            {user.isActive ? "Active" : "Inactive"}
          </p>
        </div>
        {!isSelf && (
          <form action={toggleActive}>
            <Button disabled={toggling}>
              {user.isActive ? "Deactivate" : "Activate"}
            </Button>
          </form>
        )}
      </div>
      <Messages messages={Object.values(status.errors ?? {}).flat()} />
      <details className="mt-2 text-sm">
        <summary className="cursor-pointer">Edit</summary>
        <div className="mt-3 grid gap-6 sm:grid-cols-2">
          <ProfileForm user={user} isSelf={isSelf} />
          <PasswordForm userId={user.id} />
        </div>
      </details>
    </li>
  );
}

function ProfileForm({ user, isSelf }: { user: User; isSelf: boolean }) {
  const [state, action, pending] = useActionState(
    updateUser.bind(null, { id: user.id, isActive: user.isActive }),
    {},
  );

  return (
    <form action={action} className="flex flex-col items-start gap-3">
      <TextField
        label="Name"
        name="name"
        maxLength={100}
        defaultValue={user.name}
        errors={state.errors?.name}
        required
      />
      {isSelf ? (
        <input type="hidden" name="role" value={user.role} />
      ) : (
        <SelectField
          key={user.role}
          label="Role"
          name="role"
          defaultValue={user.role}
          errors={state.errors?.role}
        >
          <option value="user">User</option>
          <option value="administrator">Administrator</option>
        </SelectField>
      )}
      <Button disabled={pending}>Save</Button>
      <Messages messages={state.errors?.form} />
      <p role="status">{state.success}</p>
    </form>
  );
}

function PasswordForm({ userId }: { userId: string }) {
  const [state, action, pending] = useActionState(
    resetUserPassword.bind(null, userId),
    {},
  );

  return (
    <form action={action} className="flex flex-col items-start gap-3">
      <TextField
        label="New password (at least 12 characters)"
        name="password"
        type="password"
        autoComplete="new-password"
        minLength={12}
        maxLength={128}
        errors={state.errors?.password}
        required
      />
      <Button disabled={pending}>Change password</Button>
      <Messages messages={state.errors?.form} />
      <p role="status">{state.success}</p>
    </form>
  );
}
