import { useState } from 'react';
import { describeSelection } from '../helpers/describeSelection';
import { filterOptions } from '../helpers/filterOptions';
import { toggleSelection } from '../helpers/toggleSelection';
import type { SelectFieldProps } from '../types/SelectFieldProps';

export function useSelectField({ options, selected, onChange, allowsMultiple = false }: SelectFieldProps) {
  const [isOpen, setIsOpen] = useState(false);
  const [query, setQuery] = useState('');
  const choose = (option: string) => (allowsMultiple ? onChange(toggleSelection(selected, option)) : (onChange([option]), setIsOpen(false)));
  return {
    isOpen,
    query,
    setQuery,
    choose,
    open: () => (setQuery(''), setIsOpen(true)),
    close: () => setIsOpen(false),
    clear: () => onChange([]),
    visibleOptions: filterOptions(options, query),
    summary: describeSelection(selected),
  };
}
