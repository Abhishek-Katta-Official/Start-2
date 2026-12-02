import { profileOptions } from '@matrimony/ui';
import { defineField as field } from '../helpers/defineField';
import type { EditorTab } from '../types/EditorTab';

const required = { isRequired: true };

export const editorTabs: readonly EditorTab[] = [
  {
    name: 'Account',
    sections: [{ title: 'Account details', fields: [
      field('account', 'profileFor', 'Profile for', 'choice', { options: [...profileOptions.profileFor, 'Client'] }),
      field('account', 'status', 'Account status', 'choice', { options: ['Pending', 'Incomplete', 'Active', 'Inactive', 'Suspended'] }),
      field('account', 'matchmakingPath', 'Matchmaking path', 'text', { isReadOnly: true }),
    ] }],
  },
  {
    name: 'Profile',
    sections: [
      { title: 'Basic information', fields: [
        field('basic', 'firstName', 'First name', 'text', required),
        field('basic', 'lastName', 'Last name', 'text', required),
        field('basic', 'gender', 'Gender', 'choice', { ...required, options: profileOptions.genders }),
        field('basic', 'dateOfBirth', 'Date of birth (YYYY-MM-DD)', 'date', required),
        field('basic', 'maritalStatus', 'Marital status', 'choice', { ...required, options: profileOptions.maritalStatuses }),
      ] },
      { title: 'Personal details', fields: [
        field('personal', 'heightCm', 'Height (cm)', 'number'),
        field('personal', 'motherTongue', 'Mother tongue', 'choice', { options: profileOptions.motherTongues }),
        field('personal', 'country', 'Country'),
        field('personal', 'state', 'State', 'choice', { options: profileOptions.states }),
        field('personal', 'city', 'City', 'choice', { options: profileOptions.cities }),
      ] },
    ],
  },
  {
    name: 'Family',
    sections: [{ title: 'Family details', fields: [
      field('family', 'fatherName', 'Father name'),
      field('family', 'fatherOccupation', 'Father occupation'),
      field('family', 'motherName', 'Mother name'),
      field('family', 'motherOccupation', 'Mother occupation'),
      field('family', 'siblingCount', 'Siblings', 'number'),
      field('family', 'familyType', 'Family type', 'choice', { options: profileOptions.familyTypes }),
      field('family', 'familyValues', 'Family values', 'choice', { options: profileOptions.familyValues }),
    ] }],
  },
  {
    name: 'Career',
    sections: [{ title: 'Education and career', fields: [
      field('career', 'highestEducation', 'Highest education', 'choice', { options: profileOptions.educations }),
      field('career', 'educationField', 'Field of study'),
      field('career', 'occupation', 'Occupation'),
      field('career', 'employer', 'Employer'),
      field('career', 'annualIncomeRange', 'Annual income', 'choice', { options: profileOptions.incomeRanges }),
    ] }],
  },
  {
    name: 'Horoscope',
    sections: [
      { title: 'Religion and horoscope', fields: [
        field('lifestyle', 'religion', 'Religion', 'choice', { options: profileOptions.religions }),
        field('lifestyle', 'community', 'Community'),
        field('lifestyle', 'caste', 'Caste'),
        field('lifestyle', 'hasHoroscopeOptIn', 'Use horoscope in matching', 'toggle', { options: profileOptions.horoscopeChoices }),
        field('lifestyle', 'birthStar', 'Birth star', 'choice', { options: profileOptions.birthStars }),
      ] },
      { title: 'Lifestyle', fields: [
        field('lifestyle', 'diet', 'Diet', 'choice', { options: profileOptions.diets }),
        field('lifestyle', 'smoking', 'Smoking', 'choice', { options: profileOptions.habits }),
        field('lifestyle', 'drinking', 'Drinking', 'choice', { options: profileOptions.habits }),
        field('lifestyle', 'aboutMe', 'About me', 'longText'),
      ] },
    ],
  },
  {
    name: 'Contact',
    sections: [{ title: 'Contact and privacy', fields: [
      field('contact', 'contactEmail', 'Email'),
      field('contact', 'alternatePhone', 'Alternate phone'),
      field('contact', 'incomeVisibility', 'Income visibility', 'choice', { options: profileOptions.incomeVisibility }),
    ] }],
  },
  {
    name: 'Preferences',
    sections: [{ title: 'Partner preferences', fields: [
      field('preferences', 'minAge', 'Minimum age', 'number'),
      field('preferences', 'maxAge', 'Maximum age', 'number'),
      field('preferences', 'minHeightCm', 'Minimum height (cm)', 'number'),
      field('preferences', 'maxHeightCm', 'Maximum height (cm)', 'number'),
      field('preferences', 'religions', 'Religions', 'multi', { options: profileOptions.religions }),
      field('preferences', 'motherTongues', 'Mother tongues', 'multi', { options: profileOptions.motherTongues }),
      field('preferences', 'cities', 'Cities', 'multi', { options: profileOptions.cities }),
      field('preferences', 'educations', 'Education', 'multi', { options: profileOptions.educations }),
      field('preferences', 'maritalStatuses', 'Marital status', 'multi', { options: profileOptions.maritalStatuses }),
      field('preferences', 'mustHaves', 'Must haves', 'multi', { options: profileOptions.mustHaves }),
    ] }],
  },
];

export const editorFields = editorTabs.flatMap((tab) => tab.sections.flatMap((section) => section.fields));
