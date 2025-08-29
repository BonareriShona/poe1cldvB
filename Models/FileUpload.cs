using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace ABCRetailers.Models
{
    public class FileUpload : ITableEntity
    {
        public string PartitionKey { get; set; } = "FileUpload";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        [Display(Name = "File Name")]
        public string FileName { get; set; } = string.Empty;

        [Display(Name = "Uploaded On")]
        public DateTime UploadedOn { get; set; } = DateTime.UtcNow;

        // Not stored in table, used for incoming file
        [Display(Name = "Select file")]
        public  IFormFile? ProofOfPayment { get; set; }
    }
}
