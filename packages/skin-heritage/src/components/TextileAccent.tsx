import type { SkinAccentProps } from '@matrimony/ui';
import { ButtaMark } from './accents/ButtaMark';
import { IkatBand } from './accents/IkatBand';
import { JaaliCorner } from './accents/JaaliCorner';
import { KanthaRule } from './accents/KanthaRule';
import { ZariEdge } from './accents/ZariEdge';

const accents = { band: IkatBand, rule: KanthaRule, mark: ButtaMark, corner: JaaliCorner, edge: ZariEdge };

export function TextileAccent(props: SkinAccentProps) {
  const Accent = accents[props.kind];
  return <Accent {...props} />;
}