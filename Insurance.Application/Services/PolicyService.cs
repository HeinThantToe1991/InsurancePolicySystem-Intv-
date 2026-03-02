using Insurance.Application.DTOs;
using Insurance.Application.Interfaces;
using Insurance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance.Application.Services
{
    public class PolicyService
    {
        private readonly IPolicyRepository _policyRepo;
        private readonly IPaymentRepository _paymentRepo;
        private readonly IEmailService _emailService;

        public PolicyService(
            IPolicyRepository policyRepo,
            IPaymentRepository paymentRepo,
            IEmailService emailService)
        {
            _policyRepo = policyRepo;
            _paymentRepo = paymentRepo;
            _emailService = emailService;
        }

        public async Task<string> PurchasePolicyAsync(PurchasePolicyRequestDto request)
        {
            // Simulate successful payment
            var payment = new PaymentTransaction
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                InvoiceNo = "INV-" + DateTime.Now.Ticks,
                Amount = request.Amount,
                Status = "Success",
                CreatedOn = DateTime.UtcNow
            };

            await _paymentRepo.AddAsync(payment);

            if (payment.Status == "Success")
            {
                var policy = new Policy
                {
                    Id = Guid.NewGuid(),
                    UserId = request.UserId,
                    ProductType = request.ProductType,
                    Status = "Active",
                    CreatedOn = DateTime.UtcNow
                };

                await _policyRepo.AddAsync(policy);

                await _emailService.SendEmailAsync(
                    "customer@email.com",
                    "Policy Purchase Successful",
                    $"Your policy for {request.ProductType} has been created."
                );

                return "Policy created successfully.";
            }

            return "Payment failed.";
        }
    }
}
