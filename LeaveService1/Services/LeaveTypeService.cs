using LeaveService.Entities;
using LeaveService.Services.Abstract;

namespace LeaveService.Services
{
    public class LeaveTypeService : LeaveTypeBase
    {
        public override List<LeaveTypeDetail> GetLeaveTypeDetails()
        {
            return new List<LeaveTypeDetail>
            {
                new() { LeaveType = LeaveTypeEnum.YillikIzin, Description = "Yıllık İzin", DefaultDays = 14, MinAge = 18 },
                new() { LeaveType = LeaveTypeEnum.UcretsizIzin, Description = "Ücretsiz İzin", DefaultDays = 0 },
                new() { LeaveType = LeaveTypeEnum.UcretliIzin, Description = "Ücretli İzin", DefaultDays = 5 },
                new() { LeaveType = LeaveTypeEnum.DogumIzni, Description = "Doğum İzni", DefaultDays = 112, Gender = "Kadın" },
                new() { LeaveType = LeaveTypeEnum.BabalikIzni, Description = "Babalık İzni", DefaultDays = 5, Gender = "Erkek" },
                new() { LeaveType = LeaveTypeEnum.EvlenmeIzni, Description = "Evlenme İzni", DefaultDays = 3 },
                new() { LeaveType = LeaveTypeEnum.OlumIzni, Description = "Ölüm İzni", DefaultDays = 3 },
                new() { LeaveType = LeaveTypeEnum.HastalikIzni, Description = "Hastalık İzni", DefaultDays = 10 },
            };
        }
    }
}
