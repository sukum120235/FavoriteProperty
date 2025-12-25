import api from "./api";

export const getFavorites = async (userId) => {
  const res = await api.get(`/favorites/${userId}`);
  return res.data;
};

export const toggleFavorite = async (userId, propertyId) => {
  const res = await api.post(
    `/favorites/toggle`,
    null,
    { params: { userId, propertyId } }
  );
  return res.data;
};
