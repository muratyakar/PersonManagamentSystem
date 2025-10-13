using LeaveService.Entities;
using LeaveService.Models;

namespace LeaveService.Utils
{
    public static class LeaveValidator
    {
        public static LeaveResponse? Validate(LeaveRequest request, List<LeaveTypeDetail> details)
        {
            var yas = CalculateAge(request.DogumTarihi);

            var izin = details.FirstOrDefault(d =>
                 d.LeaveType == request.IzinTipi &&
                 (d.Gender == null || d.Gender == request.Cinsiyet.ToString()) &&
                 (d.MinAge == null || yas >= d.MinAge) &&
                 (d.MaxAge == null || yas <= d.MaxAge));

            if (izin == null) return null;

            return new LeaveResponse
            {
                LeaveType = izin.LeaveType.ToString(),
                AllowedDays = izin.DefaultDays,
                StartDate = request.IzinBasZamani,
                EndDate = request.IzinBasZamani.AddDays(izin.DefaultDays),
                Description = izin.Description
            };
        }

        public static int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
