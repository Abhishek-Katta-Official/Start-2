import { useState } from 'react';
import type { SignInPanelProps } from '../../types/SignInPanelProps';
import { AuthColumn } from '../layout/AuthColumn';
import { OtpSignInPanel } from './OtpSignInPanel';
import { PasswordSignInPanel } from './PasswordSignInPanel';
import { SegmentedTabs } from '../navigation/SegmentedTabs';
import { SkinAccent } from '../skin/SkinAccent';
import { SkinTransition } from '../skin/SkinTransition';

const methods = ['Mobile code', 'Password'] as const;

export function SignInPanel(props: SignInPanelProps) {
  const [method, setMethod] = useState<string>(methods[0]);
  return (
    <AuthColumn>
      <SkinAccent kind="band" />
      <SegmentedTabs tabs={methods} active={method} onChange={setMethod} />
      <SkinTransition transitionKey={method} variant="tab">
        {method === methods[0] ? <OtpSignInPanel audience={props.audience} onSignedIn={props.onSignedIn} /> : <PasswordSignInPanel {...props} />}
      </SkinTransition>
    </AuthColumn>
  );
}
