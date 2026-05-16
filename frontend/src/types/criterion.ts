export interface CreateCriterionRequest {
  name: string;
  type: number;
  scaleType: number;
  isBenefit: boolean;
  weight: number;
}

export interface Criterion {
  id: number;
  name: string;
  type: number;
  scaleType: number;
  isBenefit: boolean;
  weight: number;
}