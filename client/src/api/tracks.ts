export interface TrackListItem {
  id: number;
  title: string;
  artistName: string;
  genre: string;
  status: string;
}

export interface DistributionInfo {
  dspName: string;
  submittedAt: string;
  status: string;
}

export interface TrackDetail {
  id: number;
  title: string;
  artistName: string;
  isrc: string;
  releaseDate: string;
  genre: string;
  status: string;
  distributions: DistributionInfo[];
}

const BASE = "/api";

export async function fetchTracks(status?: string): Promise<TrackListItem[]> {
  const params = new URLSearchParams();
  if (status) params.set("status", status);
  const qs = params.toString();
  const url = qs ? `${BASE}/tracks?${qs}` : `${BASE}/tracks`;
  const res = await fetch(url);
  if (!res.ok) throw new Error(`Failed to fetch tracks: ${res.statusText}`);
  return res.json();
}

export async function fetchTrack(id: number): Promise<TrackDetail> {
  const res = await fetch(`${BASE}/tracks/${id}`);
  if (!res.ok) throw new Error(`Failed to fetch track: ${res.statusText}`);
  return res.json();
}
