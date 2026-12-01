import type { PermissionMatrixRow } from '@matrimony/ui';
import { scopeCycle } from '../constants/permissionAreas';
import type { PermissionArea } from '../types/config/PermissionArea';
import type { PermissionValues } from '../types/config/PermissionValues';

export const defaultPermissionValues = (area: PermissionArea): PermissionValues =>
  Object.fromEntries(area.permissions.map((permission) => [permission.key, [...permission.defaults]]));

export const mapPermissionRows = (area: PermissionArea, values: PermissionValues): PermissionMatrixRow[] =>
  area.permissions.map((permission) => ({ key: permission.key, label: permission.label, values: values[permission.key] ?? permission.defaults }));

const nextScope = (value: string) => scopeCycle[(scopeCycle.indexOf(value as (typeof scopeCycle)[number]) + 1) % scopeCycle.length];

export const cyclePermission = (values: PermissionValues, rowKey: string, columnIndex: number): PermissionValues => ({
  ...values,
  [rowKey]: (values[rowKey] ?? []).map((value, index) => (index === columnIndex ? nextScope(value) : value)),
});
