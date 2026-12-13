export interface WelcomePathCardProps {
  numeral: string;
  title: string;
  body: string;
  points: readonly string[];
  actionLabel: string;
  onPress: () => void;
}
