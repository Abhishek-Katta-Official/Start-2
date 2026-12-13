import { useSkin } from '../../skin/useSkin';
import type { SkinAccentProps } from '../../types/SkinAccentProps';

export function SkinAccent(props: SkinAccentProps) {
  const { Accent } = useSkin();
  return <Accent {...props} />;
}