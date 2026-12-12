import type { DemoMember } from './DemoMember';

export const sriLakshmiTenantId = '0193a000-0000-7000-8000-000000000200';
export const hyderabadBranchId = '0193a000-0000-7000-8000-000000000301';
export const bengaluruBranchId = '0193a000-0000-7000-8000-000000000303';

export const demoBrokers = [
  { phoneNumber: '9000000011', displayName: 'Suresh Broker', roleCode: 'MATCHMAKER', tenantId: sriLakshmiTenantId, branchId: hyderabadBranchId },
  { phoneNumber: '9000000012', displayName: 'Padma Broker', roleCode: 'BRANCH_STAFF', tenantId: sriLakshmiTenantId, branchId: bengaluruBranchId },
] as const;

export const demoMembers: readonly DemoMember[] = [
  { phone: '9833300001', firstName: 'Ishita', lastName: 'Malhotra', gender: 'Female', dateOfBirth: '1997-04-12', heightCm: 162, city: 'Hyderabad', state: 'Telangana', motherTongue: 'Telugu', education: 'B.Tech', occupation: 'Software Engineer', employer: 'Infosys', income: '10-15 LPA', diet: 'Vegetarian', birthStar: 'Rohini', rashi: 'Vrishabha', aboutMe: 'Loves classical music, weekend treks and cooking for friends.' },
  { phone: '9833300002', firstName: 'Sravya', lastName: 'Kodali', gender: 'Female', dateOfBirth: '1998-09-03', heightCm: 158, city: 'Hyderabad', state: 'Telangana', motherTongue: 'Telugu', education: 'MBA', occupation: 'Product Manager', employer: 'Flipkart', income: '15-25 LPA', diet: 'Eggetarian', birthStar: 'Hasta', rashi: 'Kanya', aboutMe: 'Reader, runner and a big fan of street food.' },
  { phone: '9833300003', firstName: 'Nandini', lastName: 'Joshi', gender: 'Female', dateOfBirth: '1996-01-22', heightCm: 165, city: 'Hyderabad', state: 'Telangana', motherTongue: 'Telugu', education: 'MBBS', occupation: 'Doctor', employer: 'Apollo Hospitals', income: '15-25 LPA', diet: 'Vegetarian', birthStar: 'Pushya', rashi: 'Karka', aboutMe: 'Paediatrician who paints on Sundays.' },
  { phone: '9833300004', firstName: 'Tanvi', lastName: 'Deshpande', gender: 'Female', dateOfBirth: '1999-06-15', heightCm: 160, city: 'Chennai', state: 'Tamil Nadu', motherTongue: 'Tamil', education: 'CA', occupation: 'Chartered Accountant', employer: 'Deloitte', income: '10-15 LPA', diet: 'Vegetarian', birthStar: 'Swati', rashi: 'Tula', aboutMe: 'Carnatic singer and travel planner for the whole family.' },
  { phone: '9833300005', firstName: 'Aditya', lastName: 'Menon', gender: 'Male', dateOfBirth: '1994-11-08', heightCm: 178, city: 'Hyderabad', state: 'Telangana', motherTongue: 'Telugu', education: 'M.Tech', occupation: 'Data Scientist', employer: 'Microsoft', income: '25-50 LPA', diet: 'NonVegetarian', birthStar: 'Magha', rashi: 'Simha', aboutMe: 'Cricket on weekends, startups on weekdays.' },
  { phone: '9833300006', firstName: 'Rohan', lastName: 'Bhat', gender: 'Male', dateOfBirth: '1993-03-27', heightCm: 175, city: 'Vijayawada', state: 'Andhra Pradesh', motherTongue: 'Telugu', education: 'B.Com', occupation: 'Business Owner', employer: 'Naidu Traders', income: '15-25 LPA', diet: 'Vegetarian', birthStar: 'Ashwini', rashi: 'Mesha', aboutMe: 'Runs the family business and loves road trips.' },
  { phone: '9833300007', firstName: 'Siddharth', lastName: 'Kapoor', gender: 'Male', dateOfBirth: '1995-07-19', heightCm: 180, city: 'Pune', state: 'Maharashtra', motherTongue: 'Marathi', education: 'MBA', occupation: 'Consultant', employer: 'McKinsey', income: '25-50 LPA', diet: 'Eggetarian', birthStar: 'Shravana', rashi: 'Makara', aboutMe: 'Marathon runner and amateur photographer.' },
  { phone: '9833300008', firstName: 'Varun', lastName: 'Chandra', gender: 'Male', dateOfBirth: '1996-12-02', heightCm: 172, city: 'Bengaluru', state: 'Karnataka', motherTongue: 'Kannada', education: 'PhD', occupation: 'Research Scientist', employer: 'IISc', income: '10-15 LPA', diet: 'Vegetarian', birthStar: 'Mula', rashi: 'Dhanu', aboutMe: 'Physicist, chess player and filter-coffee loyalist.' },
];
