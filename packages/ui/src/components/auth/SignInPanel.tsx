import { useState } from 'react';
import type { SignInPanelProps } from '../../types/SignInPanelProps';
import { OtpSignInPanel } from './OtpSignInPanel';
import { PasswordSignInPanel } from './PasswordSignInPanel';
import { SegmentedTabs } from '../navigation/SegmentedTabs';

const methods = ['Mobile code', 'Password'] as const;

export function SignInPanel(props: SignInPanelProps) {
  const [method, setMethod] = useState<string>(methods[0]);
  return (
    <>
      <SegmentedTabs tabs={methods} active={method} onChange={setMethod} />
      {method === methods[0] ? <OtpSignInPanel audience={props.audience} onSignedIn={props.onSignedIn} /> : <PasswordSignInPanel {...props} />}
    </>
  );
}
