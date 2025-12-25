export default function PropertyCard({
  property,
  isFav,
  onToggle,
  disabled,
}) {
  return (
    <div className="card h-100 shadow-sm">
      <div className="position-relative card-img-wrapper">
        <img
          src={property.imageUrl}
          alt={property.title}
          className="card-img-top property-image"
        />
        <button
          className={`btn position-absolute top-0 end-0 m-2 rounded-circle shadow-sm
            ${isFav ? "btn-danger" : "btn-light"}`}
          style={{ width: 40, height: 40 }}
          onClick={onToggle}
          disabled={disabled}
          title={disabled ? "Please select a user first" : "Favorite"}
        >
          <i className={`bi ${isFav ? "bi-heart-fill" : "bi-heart"}`} />
        </button>
      </div>
      <div className="card-body d-flex flex-column">

        <h5
          className="card-title text-truncate d-block"
          data-bs-toggle="tooltip"
          data-bs-placement="top"
          title={property.title}
        >
          {property.title}
        </h5>

        <p className="card-text text-muted small mb-2">
          {property.location}
        </p>

        <div className="mt-auto fw-bold">
          ฿ {property.price.toLocaleString()}
        </div>
      </div>
    </div>
  );
}
