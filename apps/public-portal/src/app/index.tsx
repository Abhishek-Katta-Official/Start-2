import { StyleSheet, View } from 'react-native';
import { colors, spacing } from '@matrimony/config';
import { BrickStatisticsCard, HeroBanner, InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { WelcomeClosing } from '../components/welcome/WelcomeClosing';
import { WelcomePathCard } from '../components/welcome/WelcomePathCard';
import { WelcomeSectionHeading } from '../components/welcome/WelcomeSectionHeading';
import { WelcomeStep } from '../components/welcome/WelcomeStep';
import { apiBaseUrl } from '../constants/apiBaseUrl';
import { welcomeContent } from '../constants/welcomeContent';
import { useWelcome } from '../hooks/useWelcome';

export default function WelcomeScreen() {
  const welcome = useWelcome();
  return (
    <ScreenContainer overline="Welcome" title="A royal beginning to forever" subtitle="Self-service matrimony and trusted local marriage bureaus, together in one place.">
      <HeroBanner
        overline="Trusted by families"
        title={welcome.banner}
        body="Verified profiles with photos, privacy you control, and expert matchmakers whenever you want them."
        primaryLabel={welcome.primaryLabel}
        secondaryLabel="Visit a bureau"
        onPrimaryPress={welcome.startJourney}
        onSecondaryPress={welcome.visitBureau}
      />
      <View style={styles.section}>
        <WelcomeSectionHeading overline="Two paths" title="Choose how you search" />
        <ResponsiveGrid>
          {welcomeContent.paths.map((path) => (
            <WelcomePathCard key={path.title} {...path} onPress={() => welcome.open(path.path)} />
          ))}
        </ResponsiveGrid>
      </View>
      <View style={styles.section}>
        <WelcomeSectionHeading overline="How it works" title="Four graceful steps" />
        <View style={styles.steps}>
          {welcomeContent.steps.map((step) => (
            <WelcomeStep key={step.numeral} {...step} />
          ))}
        </View>
      </View>
      <View style={styles.section}>
        <WelcomeSectionHeading overline="Our promise" title="Built on trust" />
        <ResponsiveGrid>
          {welcomeContent.pillars.map((pillar) => (
            <InfoCard key={pillar.title} title={pillar.title} description={pillar.body} />
          ))}
          <BrickStatisticsCard title="Published profiles" description="Verified by bureau staff and visible in search." baseUrl={apiBaseUrl} route="profiles" accentColor={colors.gold} />
        </ResponsiveGrid>
      </View>
      <WelcomeClosing actionLabel={welcome.primaryLabel} onPress={welcome.startJourney} />
    </ScreenContainer>
  );
}

const styles = StyleSheet.create({
  section: { gap: spacing.lg, paddingTop: spacing.lg },
  steps: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md },
});
