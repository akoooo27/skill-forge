export interface User {
  id: string;
  displayName: string;
  email: string;
  team: string;
}

export async function getUsers(): Promise<User[]> {
  const res = await fetch("/api/users");
  return res.json();
}

export async function getUser(id: string): Promise<User> {
  const res = await fetch(`/api/users/${id}`);
  return res.json();
}
