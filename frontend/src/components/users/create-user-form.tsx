"use client";

import { useActionState } from "react";
import {
  Button,
  Messages,
  SelectField,
  TextField,
} from "@/components/ui/form";
import { createUser } from "@/services/users/actions";

export function CreateUserForm() {
  const [state, action, pending] = useActionState(createUser, {});
  const role = state.values?.role ?? "user";

  return (
    <form action={action} className="grid gap-4 sm:grid-cols-2">
      <TextField
        label="Name"
        name="name"
        maxLength={100}
        defaultValue={state.values?.name}
        errors={state.errors?.name}
        required
      />
      <TextField
        label="Email"
        name="email"
        type="email"
        autoComplete="off"
        maxLength={256}
        defaultValue={state.values?.email}
        errors={state.errors?.email}
        required
      />
      <TextField
        label="Password (at least 12 characters)"
        name="password"
        type="password"
        autoComplete="new-password"
        minLength={12}
        maxLength={128}
        errors={state.errors?.password}
        required
      />
      {/* The key makes React apply the submitted role after it resets the form. */}
      <SelectField
        key={role}
        label="Role"
        name="role"
        defaultValue={role}
        errors={state.errors?.role}
      >
        <option value="user">User</option>
        <option value="administrator">Administrator</option>
      </SelectField>
      <div className="flex items-center gap-4 sm:col-span-2">
        <Button disabled={pending}>Create user</Button>
        <Messages messages={state.errors?.form} />
        <p role="status" className="text-sm">
          {state.success}
        </p>
      </div>
    </form>
  );
}
