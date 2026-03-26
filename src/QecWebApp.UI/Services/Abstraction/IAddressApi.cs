using Qec.Contract.Address.DTOs;
using QecWebApp.UI.Models.Address;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IAddressApi
{
    Task<ApiResult<bool>> AddAddress(AddressRequest request);
    Task<ApiResult<bool>> UpdateAddress(UpdateAddressRequest request);
    Task<ApiResult<AddressResponseModel>> GetAddress(int organizationId);

}