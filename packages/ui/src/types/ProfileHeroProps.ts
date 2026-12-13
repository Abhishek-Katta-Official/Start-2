import type { ReactNode } from 'react';
import type { ProfileView } from '@matrimony/api-client';

export interface ProfileHeroProps {
  view: ProfileView;
  actions?: ReactNode;
}
