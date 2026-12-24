import { ActivityIndicator, StyleSheet, Text } from 'react-native';
import { colors, typography } from '@matrimony/config';
import { describeInterestBadges, describeInterestMeta, describeInterestNote } from '../../formatting/describeInterest';
import { listInterestActions } from '../../formatting/listInterestActions';
import { describeInterestActionLabel } from '../../helpers/describeInterestActionLabel';
import { describeMessageSheet } from '../../helpers/describeMessageSheet';
import { useInterestCardActions } from '../../hooks/useInterestCardActions';
import type { InterestCardProps } from '../../types/InterestCardProps';
import { DeclineReasonSheet } from './DeclineReasonSheet';
import { InterestMessageSheet } from './InterestMessageSheet';
import { PremiumButton } from '../actions/PremiumButton';
import { ProfileSummaryCard } from '../profiles/ProfileSummaryCard';
import { ProfileTileCard } from '../profiles/ProfileTileCard';

export function InterestCard({ interest, onAct, isBusy = false, layout = 'rows', blockedActions = [], blockedReason }: InterestCardProps) {
  const actions = useInterestCardActions(interest, onAct);
  const Card = layout === 'tiles' ? ProfileTileCard : ProfileSummaryCard;
  return (
    <Card
      name={interest.otherDisplayName}
      initials={interest.otherInitials}
      meta={describeInterestMeta(interest)}
      matchLabel={describeInterestNote(interest)}
      badges={describeInterestBadges(interest)}
    >
      {listInterestActions(interest).map((option) => (
        <PremiumButton
          key={option.action}
          label={option.label}
          variant={option.variant}
          accessibilityLabel={describeInterestActionLabel(option, interest.otherDisplayName)}
          isDisabled={isBusy || blockedActions.includes(option.action)}
          onPress={() => actions.press(option.action)}
        />
      ))}
      {blockedReason && listInterestActions(interest).some((option) => blockedActions.includes(option.action)) ? <Text style={styles.reason}>{blockedReason}</Text> : null}
      {isBusy ? <ActivityIndicator color={colors.primary} accessibilityLabel="Updating this interest" /> : null}
      <DeclineReasonSheet isVisible={actions.openAction === 'decline'} personName={interest.otherDisplayName} onConfirm={actions.confirm} onClose={actions.close} />
      <InterestMessageSheet
        isVisible={actions.openAction === 'request-information' || actions.openAction === 'respond-information'}
        title={describeMessageSheet(actions.openAction, interest.otherDisplayName)}
        onConfirm={actions.confirm}
        onClose={actions.close}
      />
    </Card>
  );
}

const styles = StyleSheet.create({ reason: { ...typography.caption, color: colors.mutedText } });
