import type { Metadata } from "next";
import { Suspense } from "react";
import { UserManagement } from "@/components/users/user-management";

export const metadata: Metadata = { title: "Users · Pulse" };

export default function UsersPage() {
  return (
    <>
      <h1 className="text-2xl font-semibold">Users</h1>
      <Suspense fallback={<p>Loading users…</p>}>
        <UserManagement />
      </Suspense>
    </>
  );
}
