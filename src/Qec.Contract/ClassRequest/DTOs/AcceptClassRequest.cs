namespace Qec.Contract.ClassRequest.DTOs;

public record AcceptClassRequest(
    int OrganizationId,
    int StudentId,
    int ReqId,
    int ClassId
);