using Microsoft.AspNetCore.Mvc;
using MVC;

namespace MyApp.Namespace
{
    public class AdminController : Controller
    {

        private readonly UserHelper _uh;
        public AdminController(UserHelper uh)
        {
            _uh=uh;
        }

        // GET: AdminController
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public IActionResult AddCourse(t_Course course)
        {
            try
            {
                bool res=_uh.AddCourse(course);

                if (res)
                {
                    return Json(new{success=true,message="Course Added Successfully"});
                }
                else
                {
                    return Json(new{success=false,message="Course Not Added Successfully"});
                }
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        [HttpGet]

        public IActionResult AllCourse()
        {
            var res=_uh.allcourse();
            return Json(res);
        }

        [HttpPost]

        public IActionResult DeleteCourse(int cid)
        {
            try
            {

                bool res=_uh.DeleteCourse(cid);

                if (res)
                {
                    return Json(new{success=true,message="Delete Success"});
                }
                else
                {
                    return Json(new{success=false,message="Delete not Success"});
                }
                
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        [HttpPost]

        public IActionResult UpdateCourse(t_Course course)
        {
            try
            {
                bool res=_uh.UpdateCourse(course);

                if (res)
                {
                    return Json(new{success=true,message="Update Success"});
                }
                else
                {
                    return Json(new{success=false,message="Update Not Success"});
                }
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        [HttpGet]
public IActionResult CourseProfit(int courseId)
{
    int students = _uh.TotalPaidStudents(courseId);
    int profit = _uh.TotalCollection(courseId);

    return Json(new
    {
        success=true,
        totalStudents = students,
        totalProfit = profit
    });
}


    }
}
