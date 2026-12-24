const maximumShown = 99;

export const describeUnreadBadge = (unreadCount: number) => (unreadCount > maximumShown ? `${maximumShown}+` : `${unreadCount}`);
