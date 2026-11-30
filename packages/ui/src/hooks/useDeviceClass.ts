import { useWindowDimensions } from 'react-native';
import { breakpoints } from '@matrimony/config';
import type { DeviceClass } from '../types/DeviceClass';

export function useDeviceClass(): DeviceClass {
  const { width } = useWindowDimensions();

  if (width >= breakpoints.laptop) {
    return 'laptop';
  }

  if (width >= breakpoints.tablet) {
    return 'tablet';
  }

  return 'mobile';
}
