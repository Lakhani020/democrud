using Microsoft.AspNetCore.Mvc;
using MVC;
using Npgsql;

namespace MyApp.Namespace
{
    public class UserController : Controller
    {

        private readonly UserHelper _uh;
        public UserController(UserHelper uh)
        {
            _uh=uh;
        }

        // GET: UserController
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]

        public IActionResult Courses()
        {
            int sem=4;

            var res=_uh.Courses(sem);

            return Json(res);
        }

        [HttpPost]

        public IActionResult Addpay(t_fees_payment fees_Payment)
        {
            try
            {

                if (_uh.IsFeesAlreadyPaid(1, fees_Payment.CourseId, fees_Payment.Semester))
{
    return Json(new { success = false, message = "Fees already paid for this course & semester" });
}


                bool res=_uh.Addpay(fees_Payment);

                if (res)
                {
                    return Json(new{success=true,message="Payment Success"});
                }
                else
                {
                    return Json(new{success=false,message="Payment Not Success"});
                }
            }
            catch(Exception e)
            {
                return Json(new{success=false,message=e.Message});
            }
        }

        

    }

   
}
