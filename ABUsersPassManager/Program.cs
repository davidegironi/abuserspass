#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger;
using AB.UI.GHF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;

namespace AB.UsersPass.Manager
{
    static class Program
    {
        public static ABUIGHFApplication uighfApplication = new ABUIGHFApplication(
            new ABUIGHFApplication.ABUIGHFApplicationConfig
            {
                licenseLevel = ABUIGHFApplication.ABUIGHFApplicationConfig.LicenseLevel.Disabled,
#if DEBUG
                permissionsLevel = ABUIGHFApplication.ABUIGHFApplicationConfig.PermissionsLevel.Disabled,
#else
                permissionsLevel = ABUIGHFApplication.ABUIGHFApplicationConfig.PermissionsLevel.FormTab,
#endif
                permissionsConnectionString = ConfigurationManager.AppSettings["permissionsConnectionString"],
                isSettingsEnabled = false,
                settingsConnectionString = ConfigurationManager.AppSettings["settingsConnectionString"],
                isConcurrecyHelperEnabled = true,
                defaultConcurrecyHelperEnabled = true,
                defaultConcurrecyHelperIsBlocking = false,
                concurrecyHelperConnectionString = ConfigurationManager.AppSettings["concurrencyHelperConnectionString"],
                defaultConsistencyCheckOnSave = false,
                userLoginPath = ConfigurationManager.AppSettings["userLoginPath"],
                userLoginArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray(),
                entryFormType = typeof(FormMain),
                entryFormParameters = null,
                displaySplashScreen = true,
                isEditingBlockEnabled = true,
                isStackTracerEnabled = true,
                isStackTracerSenderEnabled = true,
                stackTracerSenderMail = "support@aviobrain.com",
                stackTracerSenderURI = "http://aviobrain.com/services/stacktracer/stacktracerservice.php",
                stackTracerSenderSignSeed = "cxWsjHqu79N8",
                stackTracerSenderFrom = ConfigurationManager.AppSettings["stacktracerSenderFrom"],
                appWeblink = "http://www.aviobrain.com",
                languageFolder = "lang",
                language = "",
                aboutLogo = null,
                splashScreenLogo = null,
                isLoggerEventsEnabled = true,
                loggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"],
                loggerEventsExpirationDays = ABLoggerEvents.DefaultExpirationDays,
                isLoggerSQLEnabled = true,
                loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"],
                loggerSQLExpirationDays = ABLoggerSQL.DefaultExpirationDays,
                loggerSQLRecordsExpiresOnRemove = true
            });
        public static IList<AB.Permissions.ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            return new ABUIGHFFormPermissionsSchemaBuilder().BuildAndGetPermissionsSchema();
        }
        public static IList<AB.Settings.ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            return new ABUIGHFFormSettingsSchemaBuilder().BuildAndGetSettingsSchema();
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ABUIGHFApplication.Run(Program.uighfApplication);
        }
    }
}
