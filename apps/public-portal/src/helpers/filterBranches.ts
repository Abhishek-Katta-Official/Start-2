import type { Branch } from '@matrimony/api-client';

export const filterBranches = (branches: readonly Branch[], city: string, isOpenNow: boolean) =>
  branches
    .filter((branch) => (!city || branch.city === city) && (!isOpenNow || branch.opening.isOpen))
    .sort((first, second) => first.city.localeCompare(second.city) || first.name.localeCompare(second.name));
