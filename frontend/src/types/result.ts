export interface GenerateResultRequest {
  lprId: number;
}

export interface Result {
  id: number;
  alternativeId: number;
  lprId: number;
  score: number;
  rank: number;
}