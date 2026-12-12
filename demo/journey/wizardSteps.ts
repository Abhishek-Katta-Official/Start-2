import type { Page } from '@playwright/test';
import { choose, press, typeInto } from '../support/human';
import { journeyPerson as person } from './journeyPerson';

const saveAndContinue = (page: Page) => press(page, 'Save and continue');

export const wizardSteps: readonly { title: string; narration: string; fill: (page: Page) => Promise<void> }[] = [
  {
    title: 'Wizard 1/9: Basic information',
    narration: 'Name, gender, date of birth and marital status. Mandatory fields carry a *.',
    fill: async (page) => {
      await typeInto(page, 'First name *', person.firstName);
      await typeInto(page, 'Last name *', person.lastName);
      await typeInto(page, 'Display name', person.displayName);
      await choose(page, 'Gender *', 'Male');
      await typeInto(page, 'Date of birth *', person.dateOfBirth);
      await choose(page, 'Marital status *', 'Never Married');
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 2/9: Personal details',
    narration: 'Height, mother tongue and where the candidate lives.',
    fill: async (page) => {
      await typeInto(page, 'Height in cm *', person.heightCm);
      await choose(page, 'Mother tongue *', 'Telugu');
      await choose(page, 'State *', 'Telangana');
      await choose(page, 'City *', 'Hyderabad');
      await typeInto(page, 'Profile headline', 'Software architect who loves cricket and music');
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 3/9: Family details',
    narration: 'Parents, siblings, family type and values.',
    fill: async (page) => {
      await typeInto(page, "Father's name", 'Srinivas Kumar');
      await typeInto(page, "Mother's name", 'Lakshmi Kumar');
      await choose(page, 'Family type', 'Nuclear');
      await choose(page, 'Family values', 'Moderate');
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 4/9: Education and career',
    narration: 'Qualification, work and an income range that others see only as a range.',
    fill: async (page) => {
      await choose(page, 'Highest education', 'M.Tech');
      await typeInto(page, 'Occupation', 'Software Architect');
      await typeInto(page, 'Employer', 'TCS');
      await choose(page, 'Annual income range', '25-50 LPA');
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 5/9: Lifestyle and religion',
    narration: 'Religion is mandatory; diet, habits and an "about me" help matching.',
    fill: async (page) => {
      await choose(page, 'Religion *', 'Hindu');
      await choose(page, 'Diet', 'Vegetarian');
      await choose(page, 'Smoking', 'Never');
      await choose(page, 'Drinking', 'Never');
      await typeInto(page, 'About me', 'Calm, family-oriented and always up for a road trip.');
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 6/9: Horoscope',
    narration: 'Optional. Birth time and place stay private; matches see rashi and manglik status only.',
    fill: async (page) => {
      await choose(page, 'Horoscope available', 'Yes');
      await choose(page, 'Rashi', 'Simha');
      await choose(page, 'Manglik', 'No');
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 7/9: Contact and privacy',
    narration: 'Contact details are never shown to other members.',
    fill: async (page) => {
      await typeInto(page, 'Email', person.email);
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 8/9: Partner preferences',
    narration: 'Age and marital status are Must Haves: strict two-way filters. Everything else raises the compatibility score.',
    fill: async (page) => {
      await typeInto(page, 'Minimum age', '22');
      await typeInto(page, 'Maximum age', '32');
      await choose(page, 'Marital status', 'Never Married');
      await choose(page, 'Religion', 'Hindu');
      await choose(page, 'City', 'Hyderabad', 'Bengaluru');
      await saveAndContinue(page);
    },
  },
  {
    title: 'Wizard 9/9: Review and submit',
    narration: 'Completion and missing fields are checked, then the profile goes to a broker for verification.',
    fill: (page) => press(page, 'Submit for verification'),
  },
];
