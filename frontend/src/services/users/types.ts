export type UserRole = "user" | "administrator";

export type User = {
  id: string;
  email: string;
  name: string;
  role: UserRole;
  isActive: boolean;
  createdAt: string;
};

/** Result of a form submission: messages by field, or a confirmation. */
export type FormState = {
  errors?: Record<string, string[]>;
  success?: string;
  values?: Record<string, string>;
};
