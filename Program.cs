using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniERP.Controllers;
using MiniERP.Services;
using System.Diagnostics;

namespace MiniERP
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        
       

        [STAThread]
        static void Main()
        {           

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MzYzMTU1OEAzMjM4MmUzMDJlMzBuVmdqaGRpUDQzSDljOU1vcDdUQzN3QnZIU0wrK2FKd3BpMW9EejdhSHVRPQ==");
            
            Application.Run(new Form1());
            
        }
    }
}