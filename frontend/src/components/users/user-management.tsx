import { getCurrentUser } from "@/services/auth/get-current-user";
import { listUsers } from "@/services/users/list-users";
import { CreateUserForm } from "./create-user-form";
import { UserItem } from "./user-item";

export async function UserManagement() {
  const [currentUser, users] = await Promise.all([
    getCurrentUser(),
    listUsers(),
  ]);

  if (!users) {
    return <p>Only administrators can manage users.</p>;
  }

  return (
    <>
      <section>
        <h2 className="mb-4 text-lg font-medium">New user</h2>
        <CreateUserForm />
      </section>
      <section>
        <h2 className="mb-4 text-lg font-medium">All users</h2>
        <ul className="divide-y divide-neutral-200 rounded-lg border border-neutral-200 dark:divide-neutral-800 dark:border-neutral-800">
          {users.map((user) => (
            <UserItem
              key={user.id}
              user={user}
              isSelf={user.id === currentUser.id}
            />
          ))}
        </ul>
      </section>
    </>
  );
}
