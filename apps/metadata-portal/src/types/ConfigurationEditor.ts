import type { useConfigurationEditor } from '../hooks/useConfigurationEditor';

export type ConfigurationEditor<TContent> = ReturnType<typeof useConfigurationEditor<TContent>>;
