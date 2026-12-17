import type { User } from "./api";

export function ProfileCard({ user }: { user: User }) {
  return (
    <article className="profile-card">
      <h2>{user.displayName}</h2>
      <p>{user.team}</p>
      <a href={`mailto:${user.email}`}>{user.email}</a>
    </article>
  );
}
