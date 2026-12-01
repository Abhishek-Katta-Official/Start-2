const path = require('node:path');
const { getDefaultConfig } = require('expo/metro-config');

const config = getDefaultConfig(__dirname);
const portalThemeEntry = path.resolve(__dirname, '../../packages/config/src/themes/dataEntry/index.ts');

config.resolver.resolveRequest = (context, moduleName, platform) =>
  moduleName === '@matrimony/config'
    ? { type: 'sourceFile', filePath: portalThemeEntry }
    : context.resolveRequest(context, moduleName, platform);

module.exports = config;
