using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;

namespace MedicalInsurance.Domain.Entities;

public class ClaimDocument : BaseEntity
{
    public int ClaimDocumentId { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public DocumentType DocumentType { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty; 

    public string OriginalFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DateTime UploadedDate { get; set; }

    public bool IsVerified { get; set; }

    public ClaimEntity Claim { get; set; } = null!;

    public ICollection<DocumentVerificationEntity>
       DocumentVerifications
    { get; set; }
           = new List<DocumentVerificationEntity>();
}