export interface HeroBannerProps {
  overline: string;
  title: string;
  body: string;
  primaryLabel: string;
  secondaryLabel?: string;
  onPrimaryPress?: () => void;
  onSecondaryPress?: () => void;
}
