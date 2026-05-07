using System;

namespace SmartDentWeb.Entity
{
    public class XRayImage
    {
        public int XRayImageID { get; set; }
        public int PatientID { get; set; }
        public string? OriginalImagePath { get; set; }
        public string? ProcessedImagePath { get; set; }
        public string? SegmentedImagePath { get; set; }
        public string? DetectedDiseases { get; set; }
        public DateTime UploadDate { get; set; }
        public Patient? Patient { get; set; }
    }
}