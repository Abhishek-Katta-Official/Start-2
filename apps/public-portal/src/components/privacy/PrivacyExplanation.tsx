import { InfoCard } from '@matrimony/ui';

export function PrivacyExplanation() {
  return (
    <>
      <InfoCard title="Your choices apply everywhere" description="Search, matches, recommendations, interests and chat all follow these settings. They are checked on our servers, not only on this screen." />
      <InfoCard title="Blocked members never see you" description="Whatever you choose here, a member you blocked can't find your profile, see your photos or contact you." />
      <InfoCard title="Last seen and recent activity" description="Your last-seen choice also decides who can see that you were active this week." />
    </>
  );
}
