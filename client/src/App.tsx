import { Routes, Route } from "react-router-dom";
import TrackList from "./pages/TrackList";
import TrackDetail from "./pages/TrackDetail";
import "./App.css";

export default function App() {
  return (
    <div className="app">
      <Routes>
        <Route path="/" element={<TrackList />} />
        <Route path="/tracks/:id" element={<TrackDetail />} />
      </Routes>
    </div>
  );
}
