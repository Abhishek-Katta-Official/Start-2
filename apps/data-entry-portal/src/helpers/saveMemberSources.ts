import { staffMembersApi, type PartnerPreference } from '@matrimony/api-client';
import { mapSourceBody } from '../mappers/editorValuesMapper';
import type { EditorSource } from '../types/EditorSource';
import type { EditorValues } from '../types/forms/EditorValues';

const saveAccount = (userId: string, body: Record<string, unknown>) =>
  staffMembersApi.startAccount(userId, String(body.profileFor ?? 'Client')).then(() => staffMembersApi.changeStatus(userId, String(body.status || 'Active')));

const saveSource = (userId: string, source: EditorSource, body: Record<string, unknown>): Promise<unknown> =>
  source === 'account'
    ? saveAccount(userId, body)
    : source === 'preferences'
      ? staffMembersApi.savePreferences(userId, body as unknown as PartnerPreference)
      : staffMembersApi.saveProfileSection(userId, source, body);

export const saveMemberSources = (userId: string, sources: EditorSource[], values: EditorValues) =>
  sources.reduce<Promise<unknown>>((chain, source) => chain.then(() => saveSource(userId, source, mapSourceBody(values, source))), Promise.resolve());
