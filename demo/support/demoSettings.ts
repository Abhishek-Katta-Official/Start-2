export const demoSettings = {
  isHeadless: process.env.DEMO_HEADLESS === '1',
  browserChannel: process.env.DEMO_BROWSER ?? 'msedge',
  slowMoMs: Number(process.env.DEMO_SLOWMO ?? 250),
  dwellMs: Number(process.env.DEMO_DWELL ?? 3500),
  apiUrl: process.env.DEMO_API_URL ?? 'http://localhost:5001',
  memberPhone: process.env.DEMO_MEMBER_PHONE ?? '9876500001',
  bureauStaffPhone: process.env.DEMO_STAFF_PHONE ?? '9000000001',
  platformAdminPhone: process.env.DEMO_ADMIN_PHONE ?? '9000000000',
  portalUrls: {
    public: 'http://localhost:8081',
    dataEntry: 'http://localhost:8082',
    metadata: 'http://localhost:8083',
  },
};
