import { demoSettings } from '../support/demoSettings';

export const publicUrl = (path: string) => new URL(path, demoSettings.portalUrls.public).toString();
export const dataEntryUrl = (path: string) => new URL(path, demoSettings.portalUrls.dataEntry).toString();
