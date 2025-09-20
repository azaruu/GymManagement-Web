using GymApp.API.Responses;
using GymApp.Application.Interface;
using GymApp.Core.DTO.MemberDTO;
using GymApp.Core.Entities;

using Microsoft.AspNetCore.Mvc;

namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberManegeController : ControllerBase
    {
        private readonly IMemberManege _memberManege;
        public MemberManegeController(IMemberManege memberManege) => _memberManege = memberManege;



        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetMembers()
        {
            try
            {
                var member = await _memberManege.GetAllMember();

                var response = new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "success",
                    Data = member,
                    StatusCode = 200
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Get Members Error: " + ex.Message,
                    Data = null,
                    StatusCode = 400
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> MembersById(int id)
        {
            try
            {
                var ByMamber = await _memberManege.GetMemberById(id);
                if (ByMamber == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        StatusMessage = $"Member with ID {id} not found",
                        Data = null,
                        StatusCode = 404
                    });
                }

                return Ok(ByMamber);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Server Error: " + ex.Message,
                    Data = null,
                    StatusCode = 500
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult> AddMember(MemberReqDto memberDto)
        {
            try
            {
                var member = await _memberManege.AddMembers(memberDto);

                if (member == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        StatusCode = 404,
                        Data = null,
                        StatusMessage = $"PlanId {memberDto.PlanId} not found"
                    });
                }

                var response = new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Data = member,
                    StatusMessage = "Success"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Data = null,
                    StatusMessage = "Adding Error: " + ex.Message
                });
            }
        }





        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] MembersDto membersDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updated = await _memberManege.Modify(membersDto, id);
                if (updated == null)
                    return NotFound(new { message = "Member not found" });

                return Ok(new { message = "Updated successfully", data = updated });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error updating member", details = ex.Message });
            }
        }




        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMEmeber(int id)
        {
            var Membr = await _memberManege.Delete(id);
            return Ok(Membr);
        }


        [HttpGet("GetAllMemberDetails")]
        public async Task<ActionResult<ApiResponse<object>>> GetAllMembersDetails()
        {
            var all = await _memberManege.GetMemberAllDetails();
            return Ok(new ApiResponse<object> { IsSuccess = true, StatusCode = 200, Data = all, StatusMessage = "success" });
        }


    }
}
