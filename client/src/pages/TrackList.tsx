import { useCallback, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import type { TrackListItem } from "../api/tracks";
import { fetchTracks } from "../api/tracks";

const STATUSES = ["", "Draft", "Submitted", "Distributed"] as const;

export default function TrackList() {
  const [tracks, setTracks] = useState<TrackListItem[]>([]);
  const [status, setStatus] = useState<string>("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const navigate = useNavigate();

  const load = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await fetchTracks(status || undefined);
      setTracks(data);
    } catch {
      setTracks([]);
      setError("Failed to load tracks. Is the API running?");
    } finally {
      setLoading(false);
    }
  }, [status]);

  useEffect(() => {
    load();
  }, [load]);

  return (
    <div>
      <h1>Tracks</h1>
      <div className="controls">
        <label>
          Status{" "}
          <select value={status} onChange={(e) => setStatus(e.target.value)}>
            {STATUSES.map((s) => (
              <option key={s} value={s}>
                {s || "All"}
              </option>
            ))}
          </select>
        </label>
      </div>
      {loading ? (
        <p>Loading...</p>
      ) : error ? (
        <p className="error">{error}</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>Title</th>
              <th>Artist</th>
              <th>Genre</th>
              <th>Status</th>
            </tr>
          </thead>
          <tbody>
            {tracks.map((t) => (
              <tr key={t.id} onClick={() => navigate(`/tracks/${t.id}`)} className="clickable">
                <td>{t.title}</td>
                <td>{t.artistName}</td>
                <td>{t.genre}</td>
                <td>{t.status}</td>
              </tr>
            ))}
            {tracks.length === 0 && (
              <tr>
                <td colSpan={4}>No tracks found.</td>
              </tr>
            )}
          </tbody>
        </table>
      )}
    </div>
  );
}
