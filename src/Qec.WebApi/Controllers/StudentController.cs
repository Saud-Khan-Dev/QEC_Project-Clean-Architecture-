using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Student.Command.CreateAccount;
using Qec.Application.Users.Student.Query.LoginQuery;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(IMediator mediator, IMapper mapper) : ControllerBase
    {
        
    }
}
