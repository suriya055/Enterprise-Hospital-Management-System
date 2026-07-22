namespace Hospital.Domain.Patient.Common;

public enum IdentityConfidenceLevel
{
    High = 3,   // Exact match on National ID or Passport
    Medium = 2, // Match on DOB + Phone Number
    Low = 1,    // Match on Full Name + Date of Birth
    None = 0,   // No match found
}
