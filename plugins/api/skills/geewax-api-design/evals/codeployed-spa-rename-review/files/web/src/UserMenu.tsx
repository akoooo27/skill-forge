import type { User } from "./api";

export function UserMenu({ user }: { user: User }) {
  return <button className="user-menu">{user.displayName}</button>;
}
