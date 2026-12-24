import { useState } from 'react';
import { permissionMethodOptions } from '../constants/permissionMethodOptions';
import type { DeskMemberDetail } from '@matrimony/api-client';

export function useDeskPermissionForm(detail: DeskMemberDetail) {
  const [actions, setActions] = useState<string[]>(detail.permission?.actions ?? []);
  const [days, setDays] = useState(detail.dayOptions.includes(90) ? 90 : detail.dayOptions[0]);
  const [methodTitle, setMethodTitle] = useState<string>(permissionMethodOptions[0].title);
  const [note, setNote] = useState('');
  const method = permissionMethodOptions.find((option) => option.title === methodTitle)?.code ?? permissionMethodOptions[0].code;
  return { actions, setActions, days, setDays, methodTitle, setMethodTitle, method, note, setNote };
}
