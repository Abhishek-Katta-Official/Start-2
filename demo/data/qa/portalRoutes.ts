export const portalRoutes = {
  public: ['/', '/search', '/matches', '/interests', '/chat', '/shortlists', '/photo-requests', '/onboarding', '/profile', '/profile-wizard', '/preferences', '/verification', '/matchmaker', '/privacy', '/path', '/plans', '/checkout?plan=PREMIUM', '/payments', '/memberships', '/bureau', '/branches', '/notifications', '/notifications/preferences', '/account'],
  dataEntry: ['/', '/members', '/register', '/memberships', '/onboarding', '/verification', '/profiles', '/curation', '/engagement', '/desk', '/desk/workload', '/branches', '/branches/new', '/branches/moves', '/branches/0193a000-0000-7000-8000-000000000301', '/history', '/payments', '/leads', '/account'],
  metadata: ['/', '/users', '/roles', '/permissions', '/portal-ui', '/preferences', '/master-data', '/member-settings', '/profile-settings', '/preference-fields', '/search-fields', '/matching', '/engagement', '/plans', '/payments', '/gateway', '/tenants', '/back-office', '/account'],
} as const;
