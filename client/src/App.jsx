import { useEffect, useState } from "react";
import UserSelector from "./components/UserSelector";
import PropertyCard from "./components/PropertyCard";
import { getProperties } from "./services/propertyApi";
import { login , logout} from "./services/authApi";
import { getFavorites, toggleFavorite } from "./services/favoriteApi";

export default function App() {
  const [user, setUser] = useState("");
  const [properties, setProperties] = useState([]);
  const [favorites, setFavorites] = useState([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [name, setName] = useState("");
  const [error, setError] = useState("");
  const [showErrorModal, setShowErrorModal] = useState(false);

  const handleLogin = async () => {
    try {
      const res = await login(name);
      setUser(res.name);
      setError("");
    } catch (err) {
      setError("User not found");
      setShowErrorModal(true);
    }
  };

  useEffect(() => {
    getProperties().then(setProperties);
  }, []);

  useEffect(() => {
     if (!user) {
      setFavorites([]);
      return;
    }
    if (user) setMessage("");
    setLoading(true);
    getFavorites(user)
      .then(setFavorites)
      .finally(() => setLoading(false));
  }, [user]);

  const toggle = async (propertyId) => {
    if (!user) {
      setMessage("Please select a User or Login .");
      return;
    }

    setMessage("");
    await toggleFavorite(user, propertyId);
    setFavorites(await getFavorites(user));
  };

  const sortedProperties = [...properties].sort((a, b) => {
    const aFav = favorites.includes(a.id);
    const bFav = favorites.includes(b.id);

    if (aFav !== bFav) {
      return Number(bFav) - Number(aFav);
    }

    return a.title.localeCompare(b.title);
  });

  return (
    
  <div className="container py-4">
    <div className="d-flex justify-content-center align-items-center mb-4">
      <h1 className="mb-0">Property For Sell</h1>
    </div>
    
    <div className="d-flex justify-content-between align-items-center mb-4">
      <UserSelector user={user} setUser={setUser} />
    
      <div>
        {!user ? (
            <div className="d-flex gap-2 align-items-center">
              <input
                type="text"
                className="form-control"
                placeholder="Enter SampleUsername"
                value={name}
                onChange={(e) => setName(e.target.value)}
              />

              <button
                className="btn btn-primary"
                onClick={handleLogin}
                disabled={!name}
              >
                Login
              </button>
            </div>
          ) : (
            <div className="d-flex gap-2 align-items-center">
              <span className="fw-bold">👤 {user}</span>
                <button className="btn btn-outline-secondary" onClick={() => {
                  logout();
                  window.location.reload();
                  
                }}>
                  Logout
                </button>
            </div>
              )}
            </div>
        </div>
      
        {message && (
          <div className="alert alert-warning mt-3">
            {message}
          </div>
        )}

        {loading && (
          <div className="text-center my-4">
            <div className="spinner-border text-danger" />
          </div>
        )}

        <div className="row g-4">
          {sortedProperties.map(p => (
            <div className="col-12 col-sm-6 col-md-6 col-lg-3" key={p.id}>
              <PropertyCard
                property={p}
                isFav={favorites.includes(p.id)}
                onToggle={() => toggle(p.id)}
              />
            </div>
        ))}
      </div>

        {showErrorModal && (
          <div className="modal-backdrop-custom">
            <div className="modal d-block">
              <div className="modal-dialog modal-dialog-centered modal-animate">
                <div className="modal-content">
                  <div className="modal-header">
                    <h5 className="modal-title text-danger">Login Failed</h5>
                    <button
                      type="button"
                      className="btn-close"
                      onClick={() => setShowErrorModal(false)}
                    />
                  </div>

                  <div className="modal-body">
                    <p>{error}</p>
                    <ul className="mb-0 ps-3 text-grey">
                      <li>alice</li>
                      <li>bob</li>
                      <li>charlie</li>
                    </ul>
                  </div>
                </div>
              </div>
            </div>
          </div>
        )}
    </div>
  );
}
