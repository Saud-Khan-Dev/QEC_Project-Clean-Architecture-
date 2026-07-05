public record ResetPasswordRequest(
int OrganizationId,
int UserId,
string NewPassword
);