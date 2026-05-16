import { api } from "./axios";
import { RegisterLprRequest } from "../types/lpr";
import { CreateAlternativeRequest } from "../types/alternative";
import { CreateCriterionRequest } from "../types/criterion";
import { EvaluateAlternativeRequest } from "../types/vector";
import { GenerateResultRequest } from "../types/result";

export const registerLpr = (request: RegisterLprRequest) =>
  api.post("/lprs/register", request);

export const getAllLprs = () =>
  api.get("/lprs");

export const createAlternative = (request: CreateAlternativeRequest) =>
  api.post("/alternatives", request);

export const getAllAlternatives = () =>
  api.get("/alternatives");

export const getAlternativeById = (id: number) =>
  api.get(`/alternatives/${id}`);

export const updateAlternative = (
  id: number,
  request: CreateAlternativeRequest
) => api.put(`/alternatives/${id}`, request);

export const deleteAlternative = (
  id: number
) => api.delete(`/alternatives/${id}`);

export const createCriterion = (request: CreateCriterionRequest) =>
  api.post("/criteria", request);

export const getAllCriteria = () =>
  api.get("/criteria");

export const getCriterionById = (id: number) =>
  api.get(`/criteria/${id}`);

export const updateCriterion = (
  id: number,
  request: CreateCriterionRequest
) => api.put(`/criteria/${id}`, request);

export const deleteCriterion = (
  id: number
) => api.delete(`/criteria/${id}`);

export const evaluateAlternative = (
  request: EvaluateAlternativeRequest
) => api.post("/vectors/evaluate", request);

export const getAllVectors = () =>
  api.get("/vectors");

export const updateVector = (id: number, value: number) => 
  api.put(`/vectors/${id}`, { value });

export const deleteVector = (
  id: number
) => api.delete(`/vectors/${id}`);

export const generateResult = (
  request: GenerateResultRequest
) => api.post("/results/generate", request);

export const getAllResults = () =>
  api.get("/results");

export const generatePairwise = (lprId: number) =>
  api.post("/pairwise/generate", {
    lprId,
  });

export const getPairwiseByLpr = (lprId: number) =>
  api.get(`/pairwise/${lprId}`);

export const getPairwiseRanking = (lprId: number) =>
  api.get(`/pairwise/${lprId}/ranking`);

export const getVotingProfile = () =>
  api.get("/collective/voting-profile");

export const generateBorda = () =>
  api.post("/collective/borda");

export const getBorda = () =>
  api.get("/collective/borda");

export const generateSimpson = () =>
  api.post("/collective/simpson");

export const getSimpson = () =>
  api.get("/collective/simpson");

export const generateWeightedBorda = () =>
  api.post("/collective/weighted-borda");

export const getWeightedBorda = () =>
  api.get("/collective/weighted-borda");