import type { ReactNode } from 'react';
import type { ProfileView } from '@matrimony/api-client';

export interface ProfileViewCardProps {
  view: ProfileView;
  actions?: ReactNode;
}
