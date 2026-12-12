export const formatMinorUnits = (amountMinorUnits: number, currency: string) =>
  `${currency === 'INR' ? '₹' : `${currency} `}${(amountMinorUnits / 100).toLocaleString('en-IN', { maximumFractionDigits: 2 })}`;
