using AutoMapper;
using GymApp.Application.Interface;
using GymApp.Core.DTO.PaymentDTO;
using GymApp.Core.Entities;

using GymApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace GymApp.Application.Services
{
    public class PaymentService :IPaymenet
    {
        private readonly AppDbContext _appdbcontext;
        private readonly IMapper _mapper;

        public PaymentService(AppDbContext appdbcontext, IMapper mapper)
        {
            _appdbcontext = appdbcontext;
            _mapper = mapper;

        }

        public async Task<PaymentResponseDto> AddPayment(PaymentDto paymentDto)
        {
            var payment = _mapper.Map<Payment>(paymentDto);
            await _appdbcontext.payments.AddAsync(payment);
            await _appdbcontext.SaveChangesAsync();

            var response = _mapper.Map<PaymentResponseDto>(payment);
            return response;
        }


        public async Task<List<PaymentResponseDto>> GetPaymentByMember(int memberId)
        {
            var payment = await _appdbcontext.payments.
                             Where(W => W.MemberId == memberId).ToListAsync();
            return _mapper.Map<List<PaymentResponseDto>>(payment);
        }

        public async Task<decimal> GetTotalPaymentByMember(int id)
        {
            return await _appdbcontext.payments
                 .Where(W => W.MemberId == id)
                 .SumAsync(p => p.Amount);
        }



        public async Task<string> UserPaymentProcess(int memberId, decimal amount)
        {
            // 1. Find user/member
            var member = await _appdbcontext.Members.FirstOrDefaultAsync(m => m.MemberId == memberId);
            if (member == null)
                return "Member not found";
            if (amount <= 0) return "Invalid payment amount";
            // 2. Save Payment
            var payment = new Payment
            {
                MemberId = memberId,
                Amount = amount,
                Date = DateTime.UtcNow
            };

            await _appdbcontext.payments.AddAsync(payment);

            // 3. Upgrade role if User
            var user = await _appdbcontext.regiseters.FirstOrDefaultAsync(u => u.Id == memberId);
            if (user != null && user.Role == "User")
            {
                user.Role = "member";
            }

            await _appdbcontext.SaveChangesAsync();
            return "Payment successful, User upgraded to Member";
        }
    }
}
