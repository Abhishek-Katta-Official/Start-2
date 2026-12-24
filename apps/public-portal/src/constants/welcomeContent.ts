export const welcomeContent = {
  paths: [
    {
      numeral: 'I',
      title: 'Digital Matrimony',
      body: 'Search with care, on your own terms.',
      points: ['Profiles reviewed by bureau staff', 'Search by community, city and career', 'Daily matches with a compatibility score'],
      actionLabel: 'Explore plans',
      path: '/plans',
    },
    {
      numeral: 'II',
      title: 'Marriage Bureau',
      body: 'A trusted matchmaker walks with your family.',
      points: ['A matchmaker at a branch near you', 'Documents checked when a member asks', 'Introductions arranged for you'],
      actionLabel: 'Visit a bureau',
      path: '/bureau',
    },
  ],
  steps: [
    { numeral: 'I', title: 'Create your profile', body: 'Share your story and upload a profile photo. Your photo is required and moderated.' },
    { numeral: 'II', title: 'Set your preferences', body: 'Tell us what matters: values, community, education, location.' },
    { numeral: 'III', title: 'Discover matches', body: 'Receive daily recommendations and search with refined filters.' },
    { numeral: 'IV', title: 'Connect with families', body: 'Send interests, request photos and talk once both sides accept.' },
  ],
  pillars: [
    { title: 'See what was checked', body: 'Staff review every profile before it is published. A badge names the detail that was compared with a document, and when.' },
    { title: 'Privacy you control', body: 'Choose who sees your photos, contact details and activity.' },
    { title: 'Matchmakers on call', body: 'Experienced matchmakers help families when they want a guiding hand.' },
  ],
} as const;
