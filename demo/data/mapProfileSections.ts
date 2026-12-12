import type { DemoMember } from './DemoMember';

export function mapProfileSections(member: DemoMember) {
  return {
    basic: { firstName: member.firstName, middleName: '', lastName: member.lastName, displayName: `${member.firstName} ${member.lastName}`, gender: member.gender, dateOfBirth: member.dateOfBirth, maritalStatus: 'NeverMarried', numberOfChildren: null, childrenLivingWith: null },
    personal: { heightCm: member.heightCm, motherTongue: member.motherTongue, country: 'India', state: member.state, city: member.city, physicalStatus: 'Normal', headline: `${member.occupation} from ${member.city}` },
    family: { fatherName: `Mr. ${member.lastName}`, fatherOccupation: 'Retired', motherName: `Mrs. ${member.lastName}`, motherOccupation: 'Homemaker', siblingCount: null, brothersCount: 1, marriedBrothersCount: 0, sistersCount: 0, marriedSistersCount: 0, familyStatus: 'UpperMiddleClass', familyIncomeRange: '25-50 LPA', nativePlace: member.city, description: 'A warm, close-knit family.', familyType: 'Nuclear', familyValues: 'Moderate' },
    career: { highestEducation: member.education, educationField: 'Professional', occupation: member.occupation, employer: member.employer, annualIncomeRange: member.income, employmentType: 'Private', jobTitle: member.occupation, industry: 'Services', workCity: member.city, workCountry: 'India', incomeDisclosure: 'RangeOnly', incomeCurrency: null, incomeMinimum: null, incomeMaximum: null },
    lifestyle: { religion: 'Hindu', community: '', caste: '', diet: member.diet, smoking: 'Never', drinking: 'Never', aboutMe: member.aboutMe, birthStar: member.birthStar, hasHoroscopeOptIn: true, subCommunity: '', gotra: '', religiousPractice: '', fitnessLevel: 'Active', hobbies: 'Music, travel', interests: 'Books, food' },
    horoscope: { isAvailable: true, birthTime: '06:30', birthTimeAccuracy: 'Approximate', birthPlace: member.city, rashi: member.rashi, pada: 2, manglikStatus: 'No', notes: '' },
    contact: { contactEmail: `${member.firstName.toLowerCase()}@example.com`, alternatePhone: '', incomeVisibility: 'Range' },
  };
}
