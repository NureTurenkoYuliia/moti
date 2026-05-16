import axios from "axios";

export const api = axios.create({
  baseURL: "https://localhost:7084/api",
  withCredentials: true,
  headers: {
    "Content-Type": "application/json",
  },
});