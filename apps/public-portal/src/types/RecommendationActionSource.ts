export interface RecommendationActionSource {
  isExplained: boolean;
  shortlist: () => void;
  toggleExplanation: () => void;
  dismiss: () => void;
}
