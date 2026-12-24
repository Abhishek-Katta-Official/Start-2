import type { Browser } from '@playwright/test';

const sheet = 'width:900px;height:620px;box-sizing:border-box;padding:56px;background:#fdf8ec;border:14px double #8a6d3b;font-family:Georgia,serif;text-align:center;color:#2b2b2b';

const describeCertificate = (fullName: string, degree: string) => `
  <div id="sheet" style="${sheet}">
    <div style="font-size:18px;letter-spacing:3px">SAMPLE CERTIFICATE FOR THE DEMO</div>
    <h1 style="font-size:40px;margin:34px 0 8px">Demo Institute of Technology</h1>
    <p style="font-size:20px">This is to certify that</p>
    <h2 style="font-size:36px;margin:10px 0">${fullName}</h2>
    <p style="font-size:20px">has been awarded the degree of</p>
    <h2 style="font-size:30px;margin:10px 0">${degree}</h2>
    <p style="font-size:16px;margin-top:44px">Not a real document</p>
  </div>`;

export async function drawCertificate(browser: Browser, fullName: string, degree: string) {
  const page = await browser.newPage({ viewport: { width: 960, height: 680 } });
  await page.setContent(describeCertificate(fullName, degree));
  const image = await page.locator('#sheet').screenshot();
  await page.close();
  return image;
}
