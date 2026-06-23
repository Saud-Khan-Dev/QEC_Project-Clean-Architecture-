public record VerifyOTPRequest(int UserId,
  int OrganizationId,
  string Email,
  string Otp);


