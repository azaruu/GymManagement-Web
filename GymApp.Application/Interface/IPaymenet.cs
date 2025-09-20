using GymApp.Core.DTO.PaymentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Application.Interface
{
    public interface IPaymenet
    {
        Task<PaymentResponseDto> AddPayment(PaymentDto paymentDto);
        Task<List<PaymentResponseDto>> GetPaymentByMember(int memberId);
        Task<decimal> GetTotalPaymentByMember(int id);

        Task<string> UserPaymentProcess(int memberId, decimal amount);
    }
}
