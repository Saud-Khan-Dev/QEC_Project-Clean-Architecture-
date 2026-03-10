namespace Qec.Application.Users.Faculty.DTOs;

public record AssignedCourseToClassDto(
    int Id,
    CourseDto CourseDto,
    ClassDto ClassDto 
);


public record CourseDto(
    int CourseId,
    string CourseName
    );


public record ClassDto(
   int ClassId,
   string ClassName
);