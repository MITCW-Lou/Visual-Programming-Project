using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Microsoft.Data.SqlClient;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using VisualProgrammingProject.DAL;

namespace VisualProgrammingProject.Models
{
    public class ContractPdfData
    {
        public int ContractID { get; set; }
        public string RoomName { get; set; } = "";
        public string TenantName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string CitizenID { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal RentPrice { get; set; }
        public string SignedBy { get; set; } = "";
        public DateTime SignedAt { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}