import * as DocumentPicker from 'expo-document-picker';
import type { PickedUpload } from '../types/PickedUpload';

export async function pickUploadFile(types: string[]): Promise<PickedUpload | null> {
  const result = await DocumentPicker.getDocumentAsync({ type: types, copyToCacheDirectory: true, multiple: false });
  const asset = result.canceled ? null : result.assets[0];
  return asset ? { file: asset.file ?? { uri: asset.uri, name: asset.name, type: asset.mimeType ?? 'application/octet-stream' }, name: asset.name } : null;
}
