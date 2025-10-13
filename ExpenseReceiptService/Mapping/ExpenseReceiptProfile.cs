using AutoMapper;
using ExpenseReceiptService.Entities;
using ExpenseReceiptService.Models.Requests;
using ExpenseReceiptService.Models.Responses;

namespace ExpenseReceiptService.Mapping
{
    public class ExpenseReceiptProfile : Profile
    {
        public ExpenseReceiptProfile()
        {
            CreateMap<ExpenseReceiptRequest,  ExpenseReceipt>();
            CreateMap<ExpenseReceipt, ExpenseReceiptResponse>();
        }
    }
}
