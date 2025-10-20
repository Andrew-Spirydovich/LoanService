import axios from "axios";

const api = axios.create({
    baseURL: `${import.meta.env.VITE_API_URL}/loans`,
});

export const getLoans = (filters = {}) => {
    return api.get("/", { params: filters });
}

export const addLoan = (loan) => {
    return api.post("/", loan);
}

export const toggleStatus = (number) => {
    return api.patch(`/${number}/toggle-status`);
}