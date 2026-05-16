export interface CreateAlternativeRequest {
  name: string;
  description?: string;
}

export interface Alternative {
  id: number;
  name: string;
  description?: string;
}