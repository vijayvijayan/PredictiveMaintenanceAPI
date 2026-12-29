using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace PredictiveMaintenanceUtility
{
    public static class WC
    {

        public static string PredictiveMaintenanceAPIBase { get;set;}
        public const string StatusOrderPlaced = "Order Placed";
        public const string StatusProcessing = "Processing";
        public const string StatusShipped = "Shipped";
        public const string StatusDelivered = "Delivered";
        
        public const string StatusCancelled = "Cancelled";
        
        public static string FileUploadPath = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["FileUploadPath"].ToString();
        public static string CertificatePath = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["CertificatePath"].ToString();
        public static string S3BucketName = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["S3BucketName"].ToString();
        public static string CertificateFolder = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("AppSettings")["CertificateFolder"].ToString();
        
        public const string RoleAdmin = "ADMIN";
        public const string RoleCustomer = "CUSTOMER";
        
        
        public const string Success = "Success";
        public const string Error = "Error";
        public const string TokenCookie = "JWTToken";
        public enum ApiType
        {
            GET,
            POST,
            PUT,
            DELETE
        }

        

        

       


    }
}
