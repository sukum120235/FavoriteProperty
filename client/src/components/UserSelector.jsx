export default function UserSelector({ user, setUser }) {
  return (
    <div className="mb-4">
      <label className="form-label fw-semibold">Select SampleUsername</label>
      <select
        className="form-select"
        value={user}
        onChange={e => setUser(e.target.value)}
      >
        <option value="">-- Choose user --</option>
        <option value="alice">Alice</option>
        <option value="bob">Bob</option>
        <option value="charlie">Charlie</option>
      </select>
    </div>
  );
}