using LeaveWebUI.Models;
using LeaveWebUI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LeaveWebUI.Pages.Leaves
{
    public class LeaveIndexModel : PageModel
    {
        private readonly LeaveApiService _leaveService;

        public LeaveIndexModel(LeaveApiService leaveService)
        {
            _leaveService = leaveService;
        }

        [BindProperty(SupportsGet = true)]
        public int PersonelId { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool TumunuListele { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Page { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 100;

        public List<LeaveResponse> Leaves { get; set; } = new();

        public int TotalCount { get; set; }
        public int TotalPages { get; set; }

        public DateTime? DataLoadStartTime { get; set; }
        public DateTime? DataLoadEndTime { get; set; }
        public TimeSpan? DataLoadDuration { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var pageFromQuery = Request.Query["Page"].FirstOrDefault();
            var pageSizeFromQuery = Request.Query["PageSize"].FirstOrDefault();
            var tumunuListeleFromQuery = Request.Query["TumunuListele"].FirstOrDefault();

            Console.WriteLine($"Query Parameters - Page: {pageFromQuery}, PageSize: {pageSizeFromQuery}, TumunuListele: {tumunuListeleFromQuery}");
            Console.WriteLine($"Model Properties - Page: {Page}, PageSize: {PageSize}, TumunuListele: {TumunuListele}");

            if (!TumunuListele && PersonelId <= 0)
            {
                Leaves = new List<LeaveResponse>();
                TotalCount = 0;
                TotalPages = 0;
                return Page();
            }

            if (TumunuListele)
            {

                DataLoadStartTime = DateTime.Now;


                var pageParam = Request.Query["Page"].FirstOrDefault();
                var pageSizeParam = Request.Query["PageSize"].FirstOrDefault();

                var currentPage = !string.IsNullOrEmpty(pageParam) && int.TryParse(pageParam, out var p) ? p : 1;
                var currentPageSize = !string.IsNullOrEmpty(pageSizeParam) && int.TryParse(pageSizeParam, out var ps) ? ps : 100;

                Console.WriteLine($"Model: TumunuListele={TumunuListele}, Page={currentPage}, PageSize={currentPageSize}");

                var pagedResult = await _leaveService.GetPagedLeavesAsync(currentPage, currentPageSize);
                Leaves = pagedResult.Data ?? new List<LeaveResponse>();
                TotalCount = pagedResult.TotalCount;
                TotalPages = (int)Math.Ceiling((double)TotalCount / currentPageSize);


                Page = currentPage;
                PageSize = currentPageSize;


                DataLoadEndTime = DateTime.Now;
                DataLoadDuration = DataLoadEndTime.Value - DataLoadStartTime.Value;

                Console.WriteLine($"Model: Leaves Count={Leaves.Count}, TotalCount={TotalCount}, TotalPages={TotalPages}");
                Console.WriteLine($"Model: Data Load Duration={DataLoadDuration.Value.TotalMilliseconds}ms");
            }
            else if (PersonelId > 0)
            {
                Leaves = await _leaveService.GetLeavesByPersonelIdAsync(PersonelId) ?? new List<LeaveResponse>();

                TotalCount = Leaves.Count;
                TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
            }

            return Page();
        }
    }
}