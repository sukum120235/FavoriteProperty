import api from "./api";

export const login = async (name) => {
  const res = await api.post("/auth/login", { name });
  return res.data;
};

export const logout = async () => {
  await api.post("/auth/logout");
};
