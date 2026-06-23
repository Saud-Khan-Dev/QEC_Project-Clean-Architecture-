public record VerifyOTPDto(
  int UserId,
  int OrganizationId,
  string Email,
  string Otp
);