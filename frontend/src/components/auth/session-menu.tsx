import Link from "next/link";
import { Button } from "@/components/ui/form";
import { logout } from "@/services/auth/actions";
import { getCurrentUser } from "@/services/auth/get-current-user";

export async function SessionMenu() {
  const user = await getCurrentUser();

  return (
    <div className="flex items-center gap-4 text-sm">
      {user.role === "administrator" && <Link href="/users">Users</Link>}
      <span className="text-neutral-600 dark:text-neutral-400">
        {user.name}
      </span>
      <form action={logout}>
        <Button>Log out</Button>
      </form>
    </div>
  );
}
