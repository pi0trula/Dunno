export interface Command {
  id: number;
  executable: string;
  arguments: string;
  fullCommand: string;
  description: string;
  createdAt: string;
  tags: string[];
}

export async function fetchCommands(
  tag: string,
  signal?: AbortSignal,
): Promise<Command[]> {
  const url = tag
    ? `/api/commands?tag=${encodeURIComponent(tag)}`
    : "/api/commands";
  const res = await fetch(url, { signal });
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  return res.json();
}
