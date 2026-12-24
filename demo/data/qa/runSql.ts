import { execFileSync } from 'node:child_process';
import { existsSync } from 'node:fs';

const installedSqlcmd = 'C:\\Program Files\\Microsoft SQL Server\\Client SDK\\ODBC\\170\\Tools\\Binn\\SQLCMD.EXE';
const sqlcmd = existsSync(installedSqlcmd) ? installedSqlcmd : 'sqlcmd';
const sqlServer = process.env.DEMO_SQL_SERVER ?? '(localdb)\\MSSQLLocalDB';

export function runSql(query: string) {
  return execFileSync(sqlcmd, ['-I', '-S', sqlServer, '-d', 'Matrimony', '-b', '-W', '-h', '-1', '-Q', `SET NOCOUNT ON; ${query}`], { encoding: 'utf8' }).trim();
}

export function backdateReceivedInterests(receiverUserId: string, days: number) {
  return runSql(`UPDATE engagement.InterestRequests SET SentOn = DATEADD(day, -${days}, SentOn), CreatedOn = DATEADD(day, -${days}, CreatedOn) WHERE ReceiverUserId = '${receiverUserId}' AND Status = 'Pending'`);
}

export function expireInterest(interestId: string) {
  return runSql(`UPDATE engagement.InterestRequests SET ExpiresOn = DATEADD(minute, -5, SYSUTCDATETIME()) WHERE Id = '${interestId}'`);
}

export function countUserAccountsWithPhone(phone: string) {
  return Number(runSql(`SELECT COUNT(*) FROM [identity].UserAccounts WHERE PhoneNumber LIKE '%${phone}'`));
}

export function listQaMemberPhones() {
  const output = runSql(`SELECT u.PhoneNumber FROM profile.MemberProfiles p JOIN [identity].UserAccounts u ON u.Id = p.OwnerUserId WHERE p.LastName = 'Qatest'`);
  return output.split(/\r?\n/).map((line) => line.trim().replace(/^\+91/, '')).filter((line) => /^\d{10}$/.test(line));
}
