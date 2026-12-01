import { useLocalSearchParams } from 'expo-router';
import { RequireStaff } from '../../components/RequireStaff';
import { MemberEditorScreen } from '../../components/editor/MemberEditorScreen';

export default function EditMemberScreen() {
  const { userId } = useLocalSearchParams<{ userId: string }>();
  return (
    <RequireStaff>
      <MemberEditorScreen userId={userId} />
    </RequireStaff>
  );
}
