import type { OtpChallenge } from '@matrimony/api-client';
import type { AsyncAction } from './AsyncAction';

export interface OtpSignIn extends AsyncAction {
  phoneNumber: string;
  code: string;
  challenge: OtpChallenge | null;
  changePhoneNumber: (value: string) => void;
  changeCode: (value: string) => void;
  requestCode: () => void;
  verifyCode: () => void;
  restart: () => void;
}
