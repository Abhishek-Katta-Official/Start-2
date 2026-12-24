import type { BranchStaffPerson, CreateMatchmakerRequest, MatchmakerDeskRecord, MatchmakerDetailsRequest } from '@matrimony/api-client';
import type { MatchmakerFormValues } from '../types/forms/MatchmakerFormValues';

export const emptyMatchmakerForm: MatchmakerFormValues = { person: '', displayName: '', languages: '', yearsOfExperience: '', capacityLimit: '100' };

export const listMatchmakerCandidates = (staff: BranchStaffPerson[], records: MatchmakerDeskRecord[]) =>
  staff.filter((person) => person.roleCode === 'MATCHMAKER' && !records.some((record) => record.userId === person.userId && record.status !== 'Archived'));

export const mapMatchmakerForm = (record: MatchmakerDeskRecord): MatchmakerFormValues => ({
  person: '',
  displayName: record.displayName,
  languages: record.languages,
  yearsOfExperience: String(record.yearsOfExperience),
  capacityLimit: String(record.capacityLimit),
});

export const mapMatchmakerDetails = (values: MatchmakerFormValues): MatchmakerDetailsRequest => ({
  displayName: values.displayName.trim(),
  languages: values.languages.trim(),
  yearsOfExperience: Number(values.yearsOfExperience) || 0,
});

export const mapCreateMatchmakerRequest = (values: MatchmakerFormValues, branchId: string, userId: string): CreateMatchmakerRequest => ({
  ...mapMatchmakerDetails(values),
  branchId,
  userId,
  capacityLimit: Number(values.capacityLimit) || 0,
});
