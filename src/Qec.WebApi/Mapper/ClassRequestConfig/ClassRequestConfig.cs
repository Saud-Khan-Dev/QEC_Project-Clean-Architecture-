using Mapster;
using Qec.Application.Users.Faculty.Command.AcceptStudentRequest;
using Qec.Application.Users.Student.Command.MakeRequestForClass;
using Qec.Contract.ClassRequest.DTOs;

namespace Qec.WebApi.Mapper.ClassRequestConfig;

public class ClassRequestConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<RequestForClassRequest, MakeRequestForClassCommand>()
      .Map(des => des.Dto, src => src);

    config.NewConfig<AcceptClassRequest, AcceptStudentRequestCommand>()
      .Map(des => des.Dto, src => src);

  }
}