import { useEffect, useState } from "react";
import { useParams, Link } from "react-router-dom";
import type { TrackDetail as TrackDetailType } from "../api/tracks";
import { fetchTrack } from "../api/tracks";

export default function TrackDetail() {
  const { id } = useParams<{ id: string }>();
  const [track, setTrack] = useState<TrackDetailType | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;
    setLoading(true);
    setError(null);
    fetchTrack(Number(id))
      .then(setTrack)
      .catch(() => {
        setTrack(null);
        setError("Failed to load track. Is the API running?");
      })
      .finally(() => setLoading(false));
  }, [id]);

  if (loading) return <p>Loading...</p>;
  if (error) return <p className="error">{error} <Link to="/">Back to list</Link></p>;
  if (!track) return <p>Track not found. <Link to="/">Back to list</Link></p>;

  return (
    <div>
      <Link to="/" className="back">&larr; Back to tracks</Link>
      <h1>{track.title}</h1>
      <dl className="details">
        <dt>Artist</dt>
        <dd>{track.artistName}</dd>
        <dt>ISRC</dt>
        <dd>{track.isrc}</dd>
        <dt>Release Date</dt>
        <dd>{track.releaseDate}</dd>
        <dt>Genre</dt>
        <dd>{track.genre}</dd>
        <dt>Status</dt>
        <dd>{track.status}</dd>
      </dl>
      <h2>Distribution</h2>
      {track.distributions.length === 0 ? (
        <p>Not yet distributed.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>DSP</th>
              <th>Status</th>
              <th>Submitted</th>
            </tr>
          </thead>
          <tbody>
            {track.distributions.map((d, i) => (
              <tr key={i}>
                <td>{d.dspName}</td>
                <td>{d.status}</td>
                <td>{new Date(d.submittedAt).toLocaleDateString()}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}
