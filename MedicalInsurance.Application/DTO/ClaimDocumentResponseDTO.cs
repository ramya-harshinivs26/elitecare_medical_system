using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Application.DTO
{
    public class ClaimDocumentResponseDTO
    {
        public int ClaimDocumentId { get; set; }

        public string ClaimNumber { get; set; }
            = string.Empty;

        public DocumentType DocumentType { get; set; }

        public string FileName { get; set; }
            = string.Empty;

        public string FilePath { get; set; }
            = string.Empty;
            
        public string OriginalFileName { get; set; }
            = string.Empty;

        public bool IsVerified { get; set; }

        public DateTime UploadedDate { get; set; }
    }
}