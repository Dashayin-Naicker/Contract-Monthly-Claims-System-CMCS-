using System.Security.Claims;
namespace ST10378422_PROG6212_POE.Models
{
    // Represents a document uploaded for lecturer claims, including metadata and content
    public class Document
    {
        // Unique identifier for the document
        public int DocumentId { get; set; }

        // Name of the file (e.g., "ClaimDocument.pdf") (nullable if not specified)
        public string? FileName { get; set; }

        // Type of the file (e.g., "application/pdf", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") (nullable if not specified)
        public string? FileType { get; set; }

        // Binary data of the document file (nullable to accommodate documents that may not have been uploaded)
        public byte[]? DocumentData { get; set; }

        // Date when the document was uploaded (nullable if the document has not been uploaded)
        public DateTime? UploadDate { get; set; }

        // Username or identifier of the person who uploaded the document (nullable if not specified)
        public string? UploadedBy { get; set; }

        // Brief description of the document's contents or purpose (nullable if not provided)
        public string? Description { get; set; }

        // Navigation property to associated LecturerClaims (represents all claims linked to this document)
        public virtual ICollection<LecturerClaim> LecturerClaims { get; set; } = new List<LecturerClaim>();
    }
}
