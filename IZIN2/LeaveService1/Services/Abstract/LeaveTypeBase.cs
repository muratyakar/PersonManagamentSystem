using LeaveService.Entities;

namespace LeaveService.Services.Abstract
{
    public abstract class LeaveTypeBase
    {
        public abstract List<LeaveTypeDetail> GetLeaveTypeDetails();
    }
}

