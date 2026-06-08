using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;
using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Application.DTO
{
    public class UploadClaimDocumentDTO
    {
        public string ClaimNumber { get; set; }
            = string.Empty;

        public DocumentType DocumentType { get; set; }

        public string FileName { get; set; }
            = string.Empty;

        public string FilePath { get; set; }
            = string.Empty;

        public IFormFile File { get; set; }
             = null!;
    }
}
