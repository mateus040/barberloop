const mode = import.meta.env.VITE_DATA_MODE || "mock";
export const dataMode = mode;
const base = (import.meta.env.VITE_API_BASE_URL || "/api").replace(/\/$/, "");

export class ApiError extends Error {
  constructor(message, status = 0) { super(message); this.status = status; }
}
export async function request(path, { signal, ...options } = {}) {
  let response;
  try {
    response = await fetch(`${base}${path}`, { credentials: "include", ...options, signal, headers: { Accept: "application/json", ...(options.body ? { "Content-Type": "application/json" } : {}), ...options.headers } });
  } catch (error) {
    if (error.name === "AbortError") throw error;
    throw new ApiError("Não foi possível conectar à API. Verifique a conexão e tente novamente.");
  }
  if (!response.ok) {
    let message;
    try { const body = await response.json(); message = body.title || body.message; } catch { /* HTTP response without JSON body */ }
    if (response.status === 401) message = "Sua sessão não está ativa. Entre para acessar a agenda.";
    if (response.status === 403) message = "Seu perfil não permite acessar esta informação.";
    throw new ApiError(message || `Não foi possível concluir a solicitação (${response.status}).`, response.status);
  }
  if (response.status === 204) return null;
  const type = response.headers.get("content-type") || "";
  if (!type.includes("json")) throw new ApiError("A API retornou uma resposta inesperada. Verifique a configuração.");
  return response.json();
}

export const api = {
  login: (payload) => request("/auth/login", { method: "POST", body: JSON.stringify(payload) }),
  logout: () => request("/auth/logout", { method: "POST" }),
  shop: (signal) => request("/panel/shop", { signal }),
  catalog: (signal) => request("/panel/catalog", { signal }),
  appointments: (from, to, signal) => request(`/panel/appointments?${new URLSearchParams({ from, to })}`, { signal }),
  createAppointment: (body, key, token) => request("/panel/appointments", { method: "POST", headers: { "Idempotency-Key": key, "X-Booking-Token": token }, body: JSON.stringify(body) }),
  reschedule: (id, body) => request(`/panel/appointments/${encodeURIComponent(id)}/reschedule`, { method: "POST", body: JSON.stringify(body) }),
  createBlock: (body) => request("/panel/blocks", { method: "POST", body: JSON.stringify(body) }),
  removeBlock: (id) => request(`/panel/blocks/${encodeURIComponent(id)}`, { method: "DELETE" }),
  changeStatus: (id, status, reason) => request(`/panel/appointments/${encodeURIComponent(id)}/status`, { method: "PATCH", body: JSON.stringify({ status, reason }) }),
  search: (filters, signal) => {
    const query = new URLSearchParams();
    for (const [key, value] of Object.entries(filters)) if (value) query.set(key, value);
    return request(`/public/shops${query.size ? `?${query}` : ""}`, { signal });
  },
};
