using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetStudentMarks;

public record GetStudentMarksQuery(int OrganizationId, int StudentId, int ClassId) : IRequest<Result<List<GetStudentMarksDto>>>;