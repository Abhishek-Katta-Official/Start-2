export interface NotificationItemView {
  id: string;
  title: string;
  body: string;
  time: string;
  isUnread: boolean;
  countLabel: string | null;
  route: string | null;
}
