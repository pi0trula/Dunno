import { useCallback, useEffect, useState } from "react";
import { fetchCommands, type Command } from "./api";

type State =
  | { status: "loading" }
  | { status: "error"; message: string }
  | { status: "success"; commands: Command[] };

export default function App() {
  const [state, setState] = useState<State>({ status: "loading" });
  const [attempt, setAttempt] = useState(0);
  const [input, setInput] = useState("");
  const [tag, setTag] = useState("");

  useEffect(() => {
    const id = setTimeout(() => setTag(input.trim()), 300);
    return () => clearTimeout(id);
  }, [input]);

  useEffect(() => {
    const controller = new AbortController();
    setState({ status: "loading" });
    fetchCommands(tag, controller.signal)
      .then((commands) => setState({ status: "success", commands }))
      .catch((e: Error) => {
        if (e.name === "AbortError") return;
        setState({ status: "error", message: e.message });
      });
    return () => controller.abort();
  }, [tag, attempt]);

  const retry = useCallback(() => setAttempt((n) => n + 1), []);

  return (
    <main>
      <h1>Dunno</h1>
      <input
        type="search"
        className="filter"
        placeholder="Filter by tag…"
        value={input}
        onChange={(e) => setInput(e.target.value)}
      />
      {state.status === "loading" && <p role="status">Loading…</p>}
      {state.status === "error" && (
        <div className="error" role="alert">
          <p>Failed to load commands: {state.message}</p>
          <button onClick={retry}>Retry</button>
        </div>
      )}
      {state.status === "success" && state.commands.length === 0 && (
        <p>
          {tag ? `No commands with tag “${tag}”.` : "No commands saved yet."}
        </p>
      )}
      {state.status === "success" && state.commands.length > 0 && (
        <ul className="commands">
          {state.commands.map((c) => (
            <li key={c.id}>
              <code>{c.fullCommand}</code>
              {c.description && <p>{c.description}</p>}
              {c.tags.length > 0 && (
                <div className="tags">
                  {c.tags.map((t) => (
                    <span key={t} className="tag">
                      {t}
                    </span>
                  ))}
                </div>
              )}
            </li>
          ))}
        </ul>
      )}
    </main>
  );
}
