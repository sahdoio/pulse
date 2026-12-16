import type { ComponentProps } from "react";

const control =
  "w-full rounded-md border border-neutral-300 bg-transparent px-3 py-2 dark:border-neutral-700";

type FieldProps = { label: string; errors?: string[] };

export function TextField({
  label,
  errors,
  ...input
}: FieldProps & ComponentProps<"input">) {
  return (
    <label className="block text-sm">
      <span className="mb-1 block">{label}</span>
      <input {...input} className={control} aria-invalid={Boolean(errors)} />
      <Messages messages={errors} />
    </label>
  );
}

export function SelectField({
  label,
  errors,
  children,
  ...select
}: FieldProps & ComponentProps<"select">) {
  return (
    <label className="block text-sm">
      <span className="mb-1 block">{label}</span>
      <select {...select} className={control} aria-invalid={Boolean(errors)}>
        {children}
      </select>
      <Messages messages={errors} />
    </label>
  );
}

export function Messages({ messages }: { messages?: string[] }) {
  return messages?.map((message) => (
    <span
      key={message}
      role="alert"
      className="mt-1 block text-sm text-red-700 dark:text-red-400"
    >
      {message}
    </span>
  ));
}

export function Button(props: ComponentProps<"button">) {
  return (
    <button
      {...props}
      className="cursor-pointer rounded-md border border-neutral-300 px-3 py-2 text-sm hover:bg-neutral-100 disabled:cursor-default disabled:opacity-50 dark:border-neutral-700 dark:hover:bg-neutral-900"
    />
  );
}
